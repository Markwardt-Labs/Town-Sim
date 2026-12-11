namespace Markwardt.TownSim;

/// <summary>The machines that turn what the farm grows into finer goods over some days.</summary>
internal interface IMachines
{
    /// <summary>Gets whether a placed thing is a machine.</summary>
    /// <param name="context">The game.</param>
    /// <param name="item">The placed item.</param>
    /// <returns>True when it makes something.</returns>
    bool IsMachine(ISimContext context, string item);

    /// <summary>Gets whether a machine holds something it would lose by being taken up.</summary>
    /// <param name="context">The game.</param>
    /// <param name="machine">The placed machine.</param>
    /// <returns>True when something put in is still inside.</returns>
    bool IsBusy(ISimContext context, MapObject machine);

    /// <summary>Takes what a machine made, or puts the held item in it.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="map">The map.</param>
    /// <param name="target">The machine's tile.</param>
    /// <param name="machine">The machine.</param>
    void Tend(ISimContext context, PlayerState player, MapState map, Cell target, MapObject machine);

    /// <summary>Lets a day pass for every machine.</summary>
    /// <param name="context">The game.</param>
    void NewDay(ISimContext context);
}

/// <inheritdoc />
internal sealed class Machines : IMachines
{
    /// <inheritdoc />
    public bool IsMachine(ISimContext context, string item)
        => context.Catalog.Machines.Any(recipe => recipe.Machine == item);

    /// <inheritdoc />
    public bool IsBusy(ISimContext context, MapObject machine)
        => machine.Making is not null && context.Catalog.Machines.Any(recipe => recipe.Machine == machine.Item && recipe.Input is not null);

    /// <inheritdoc />
    public void Tend(ISimContext context, PlayerState player, MapState map, Cell target, MapObject machine)
    {
        string name = context.Catalog.Items[machine.Item].Name.ToLowerInvariant();

        if (machine.Making is { } making)
        {
            if (machine.Age > 0)
            {
                context.Toast(player.Id, $"The {name} needs {machine.Age} more {(machine.Age == 1 ? "day" : "days")}.");
                return;
            }

            if (!player.Inventory.HasRoom(context.Catalog.Items[making]))
            {
                context.Toast(player.Id, "Your pack is full.");
                return;
            }

            context.Give(player, making, machine.Yield);
            context.State.World.Count("artisan", machine.Yield);
            context.Sound("pick", map.Id, target.X, target.Y);
            machine.Making = null;
            Restart(context, machine);
            context.Touch(map, target);
            return;
        }

        MachineRecipe? recipe = context.Catalog.Machines.FirstOrDefault(known => known.Machine == machine.Item && known.Input is not null && known.Input == player.Held);

        if (recipe is null)
        {
            Restart(context, machine);
            context.Touch(map, target);
            List<string> takes = [.. context.Catalog.Machines.Where(known => known.Machine == machine.Item && known.Input is not null).Select(known => context.Catalog.Items[known.Input!].Name.ToLowerInvariant())];
            context.Toast(player.Id, takes.Count == 0 ? (machine.Making is null ? "The bees are resting." : "The bees get to work.") : $"Hold {(takes.Count > 3 ? "a fruit, vegetable or other ingredient" : string.Join(" or ", takes))} to put in the {name}.");
            return;
        }

        player.Inventory.Remove(recipe.Input!);
        Load(machine, recipe);
        context.Touch(map, target);
        context.Sound("craft", map.Id, target.X, target.Y);
    }

    /// <inheritdoc />
    public void NewDay(ISimContext context)
    {
        foreach (MapState map in context.State.Maps.Values)
        {
            foreach ((int index, MapObject machine) in map.Objects.Where(pair => pair.Value.Kind == ObjectKind.Placed && IsMachine(context, pair.Value.Item)))
            {
                if (machine.Making is null)
                {
                    Restart(context, machine);
                }
                else if (machine.Age > 0)
                {
                    machine.Age--;
                }

                context.Touch(map, map.CellAt(index));
            }
        }
    }

    // A machine that takes nothing, such as a bee house, starts over by itself; there are no flowers in winter.
    private void Restart(ISimContext context, MapObject machine)
    {
        if (context.State.World.Season != Season.Winter && context.Catalog.Machines.FirstOrDefault(known => known.Machine == machine.Item && known.Input is null) is { } recipe)
        {
            Load(machine, recipe);
        }
    }

    private void Load(MapObject machine, MachineRecipe recipe)
    {
        machine.Making = recipe.Output;
        machine.Yield = recipe.Count;
        machine.Age = recipe.Days;
    }
}
