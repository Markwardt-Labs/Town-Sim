namespace Markwardt.TownSim;

internal sealed partial class GameMenu
{
    private void Crew(VBoxContainer page, GameState state, PlayerState self)
    {
        WorldFacts world = state.World;
        string today = self.RoleDay == world.Day ? "Role changed today." : self.Role.Length == 0 ? "No role." : $"{services.Catalog.Roles.First(known => known.Id == self.Role).Name}.";
        Note(page, today, 8);

        foreach (RoleInfo role in services.Catalog.Roles)
        {
            string mine = role.Id == self.Role ? " Yours." : "";
            string others = string.Join(", ", state.Players.Values.Where(other => other != self && other.Role == role.Id).Select(other => other.Name));
            HBoxContainer row = Entry(page, "role_" + role.Id, $"{role.Name}.{mine}\n{role.Gain} {role.Lends}{(others.Length > 0 ? $"\n{others}." : "")}");
            Button take = services.Ui.Button("Take", () => send(new PlayerCommand { Kind = CommandKind.Crew, Text = "role:" + role.Id }));
            take.Disabled = role.Id == self.Role || self.RoleDay == world.Day;
            take.SizeFlagsVertical = SizeFlags.ShrinkCenter;
            row.AddChild(take);
        }

        if (self.Role.Length > 0)
        {
            Button leave = services.Ui.Button("No role", () => send(new PlayerCommand { Kind = CommandKind.Crew, Text = "role:" }));
            leave.Disabled = self.RoleDay == world.Day;
            page.AddChild(leave);
        }

        foreach (CrewProjectInfo info in services.Catalog.CrewProjects)
        {
            world.Crew.TryGetValue(info.Id, out CrewState? crew);

            if (crew is null || crew.Finished > 0)
            {
                if (state.Offers(info))
                {
                    HBoxContainer offer = Entry(page, "item_" + info.Steps[0].Needs.Keys.First(), $"{info.Name}: {info.Text}\n{(info.Days > 0 ? $"{info.Days} days. " : "")}{info.Gold}g to the purse.");
                    Button start = services.Ui.Button("Begin", () => send(new PlayerCommand { Kind = CommandKind.Crew, Text = "start:" + info.Id }));
                    start.SizeFlagsVertical = SizeFlags.ShrinkCenter;
                    offer.AddChild(start);
                }
                else if (crew is not null)
                {
                    Note(page, $"{info.Name}: finished {world.Date(crew.Finished)}.", 7, services.Ui.Good);
                }

                continue;
            }

            Project(page, state, self, info, crew);
        }
    }

    private void Project(VBoxContainer page, GameState state, PlayerState self, CrewProjectInfo info, CrewState crew)
    {
        WorldFacts world = state.World;
        PanelContainer strip = services.Ui.Strip();
        page.AddChild(strip);
        VBoxContainer column = services.Ui.Column(3);
        strip.AddChild(column);
        column.AddChild(services.Ui.Text($"{info.Name}: {crew.Percent(info)}%{(crew.Deadline > 0 ? $", until {world.Date(crew.Deadline)}" : "")}", 8, services.Ui.Heading));
        column.AddChild(Meter(crew.Percent(info), 100, services.Ui.Good, 6));

        foreach (CrewStepInfo step in info.Steps)
        {
            bool done = crew.IsDone(step);
            string who = step.Role is null ? "" : $" ({services.Catalog.Roles.First(known => known.Id == step.Role).Name})";
            column.AddChild(services.Ui.Text($"{step.Name}{who}{(done ? ": done" : "")}", 7, done ? services.Ui.Good : null));

            if (done)
            {
                continue;
            }

            bool may = state.May(self, info, step);

            foreach ((string item, int needed) in step.Needs)
            {
                int lacking = crew.Lacks(step, item);

                if (lacking == 0)
                {
                    continue;
                }

                HBoxContainer line = services.Ui.Row(4);
                column.AddChild(line);
                Label counts = services.Ui.Text($"{services.Catalog.Items[item].Name} {needed - lacking}/{needed}", 7);
                counts.SizeFlagsHorizontal = SizeFlags.ExpandFill;
                line.AddChild(counts);
                Button give = services.Ui.Button("Give", () => send(new PlayerCommand { Kind = CommandKind.Crew, Text = $"give:{info.Id}:{step.Id}", Target = item }));
                give.Disabled = !may || self.Inventory.CountOf(item) == 0 || step.Depth > world.Total("depth");
                line.AddChild(give);
            }

            if (step.Role is not null && !may)
            {
                HBoxContainer hire = services.Ui.Row(4);
                column.AddChild(hire);
                Label fee = services.Ui.Text($"A neighbor for the day: {step.Fee}g", 7);
                fee.SizeFlagsHorizontal = SizeFlags.ExpandFill;
                hire.AddChild(fee);
                Button pay = services.Ui.Button("Hire", () => send(new PlayerCommand { Kind = CommandKind.Crew, Text = $"hire:{info.Id}:{step.Id}" }));
                pay.Disabled = world.Money < step.Fee || !state.Villagers.Values.Any(villager => villager.Arrived);
                hire.AddChild(pay);
            }
        }

        if (crew.Credit.Count > 0)
        {
            column.AddChild(services.Ui.Text(string.Join(", ", crew.Credit.OrderByDescending(pair => pair.Value).Select(pair => $"{(state.Players.TryGetValue(pair.Key, out PlayerState? named) ? named.Name : "Away")} {pair.Value}")), 7));
        }
    }

    private void Stop(VBoxContainer page, GameState state, PlayerState self)
    {
        if (services.Catalog.Stops.FirstOrDefault(known => known.Id == villager) is not { } here)
        {
            Close();
            return;
        }

        WorldFacts world = state.World;
        StopService service = state.ServiceOf(here);
        Note(page, $"{here.Name}. {service.Words}", 8, service.Running ? services.Ui.Good : services.Ui.Bad);

        if (here.Keeper is { } keeper)
        {
            Note(page, keeper + ".", 7);
        }

        string[] waiting = [.. state.Players.Values.Where(other => other.Connected && other.Boarding == here.Id).Select(other => other.Name)];
        bool waits = self.Boarding == here.Id;
        HBoxContainer party = Entry(page, "ui_coin", waiting.Length == 0 ? "Nobody is waiting to go along." : $"Waiting: {string.Join(", ", waiting)}.");
        Button wait = services.Ui.Button(waits ? "Stop waiting" : "Wait", () => send(new PlayerCommand { Kind = CommandKind.Wait, Number = waits ? 0 : 1 }));
        wait.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        party.AddChild(wait);

        foreach (StopInfo to in services.Catalog.Stops.Where(known => known.Kind == here.Kind && known.Id != here.Id))
        {
            string? barred = state.Barred(to);
            bool skiff = here.Back == to.Id;
            string cost = skiff ? "Free." : $"{state.FareTo(to, services.Catalog.FareOff(state.World))}g{(to.Tokens > 0 ? $", {to.Tokens} {services.Catalog.Items[to.Token ?? ""].Name.ToLowerInvariant()}" : "")}.";

            if (barred == "Not open yet.")
            {
                continue;
            }

            HBoxContainer row = Entry(page, here.Kind == StopKind.Ferry ? "ferry_post" : "caravan_wagon", $"{to.Name}. {(barred ?? cost)}");
            Button go = services.Ui.Button("Go", () => send(new PlayerCommand { Kind = CommandKind.Ride, Text = to.Id }));
            go.Disabled = barred is not null || (!skiff && !service.Running);
            go.SizeFlagsVertical = SizeFlags.ShrinkCenter;
            row.AddChild(go);
        }

        if (here.Errand is { } errand && world.Total("errand_" + here.Id) == 0)
        {
            HBoxContainer row = Entry(page, "item_" + errand.Item, $"{(here.Keeper ?? "").Split(' ')[0]} asks for {errand.Count} {services.Catalog.Items[errand.Item].Name.ToLowerInvariant()}.");
            Button hand = services.Ui.Button("Give", () => send(new PlayerCommand { Kind = CommandKind.Deliver }));
            hand.Disabled = self.Inventory.CountOf(errand.Item) < errand.Count;
            hand.SizeFlagsVertical = SizeFlags.ShrinkCenter;
            row.AddChild(hand);
        }

        if (services.Catalog.Stalls.TryGetValue(here.Id, out IReadOnlyList<ShopItem>? wares))
        {
            foreach (ShopItem ware in wares)
            {
                HBoxContainer row = Entry(page, "item_" + ware.Item, $"{services.Catalog.Items[ware.Item].Name}{(ware.Count > 1 ? $" x{ware.Count}" : "")}: {ware.Price}g");
                Button buy = services.Ui.Button("Buy", () => send(new PlayerCommand { Kind = CommandKind.Buy, Target = here.Id, Text = ware.Item }));
                buy.Disabled = world.Money < ware.Price;
                buy.SizeFlagsVertical = SizeFlags.ShrinkCenter;
                row.AddChild(buy);
            }
        }
    }
}
