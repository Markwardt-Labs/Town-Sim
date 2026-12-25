namespace Markwardt.TownSim;

internal sealed partial class GameMenu
{
    private void Crew(VBoxContainer page, GameState state, PlayerState self)
    {
        WorldFacts world = state.World;

        if (self.RoleDay == world.Day)
        {
            Note(page, "Role changed today.", 8);
        }

        foreach (RoleInfo role in services.Catalog.Roles)
        {
            string mine = role.Id == self.Role ? ", yours" : "";
            string others = string.Join(", ", state.Players.Values.Where(other => other != self && other.Role == role.Id).Select(other => other.Name));
            HBoxContainer row = Entry(page, "role_" + role.Id, $"{role.Name}{mine}\n{role.Gain} {role.Lends}{(others.Length > 0 ? $"\n{others}." : "")}");
            Button take = services.Ui.Button("Take", () => send(new PlayerCommand { Kind = CommandKind.Crew, Text = "role:" + role.Id }));
            Bar(take, role.Id == self.Role ? "Yours already." : self.RoleDay == world.Day ? "Role changed today." : null);
            take.SizeFlagsVertical = SizeFlags.ShrinkCenter;
            row.AddChild(take);
        }

        if (self.Role.Length > 0)
        {
            Button leave = services.Ui.Button("No Role", () => send(new PlayerCommand { Kind = CommandKind.Crew, Text = "role:" }));
            Bar(leave, self.RoleDay == world.Day ? "Role changed today." : null);
            page.AddChild(leave);
        }

        foreach (CrewProjectInfo info in services.Catalog.CrewProjects)
        {
            world.Crew.TryGetValue(info.Id, out CrewState? crew);

            if (crew is null || crew.Finished > 0)
            {
                if (state.Offers(info))
                {
                    HBoxContainer offer = Entry(page, "item_" + info.Steps[0].Needs.Keys.First(), $"{info.Name}: {info.Text}\n{(info.Days > 0 ? $"{info.Days} days." : "")}");
                    HBoxContainer end = Aside(offer);
                    Pays(end, "Pays", info.Gold);
                    Button start = services.Ui.Button("Begin", () => send(new PlayerCommand { Kind = CommandKind.Crew, Text = "start:" + info.Id }));
                    start.SizeFlagsVertical = SizeFlags.ShrinkCenter;
                    end.AddChild(start);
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
                Bar(give, step.Depth > world.Total("depth") ? $"Mine floor {step.Depth} has not been reached." : !may ? $"Only a {services.Catalog.Roles.First(known => known.Id == step.Role).Name} can do this." : self.Inventory.CountOf(item) == 0 ? "Not in your pack." : null);
                line.AddChild(give);
            }

            if (step.Role is not null && !may)
            {
                HBoxContainer hire = services.Ui.Row(4);
                column.AddChild(hire);
                Label fee = services.Ui.Text("A neighbor for the day", 7);
                fee.SizeFlagsHorizontal = SizeFlags.ExpandFill;
                hire.AddChild(fee);
                Cost(hire, state, step.Fee);
                Button pay = services.Ui.Button("Hire", () => send(new PlayerCommand { Kind = CommandKind.Crew, Text = $"hire:{info.Id}:{step.Id}" }));
                Bar(pay, !state.Villagers.Values.Any(villager => villager.Arrived) ? "There is no neighbor here to hire." : world.Money < step.Fee ? "Not enough gold." : null);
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
        Button wait = services.Ui.Button(waits ? "Stop Waiting" : "Wait", () => send(new PlayerCommand { Kind = CommandKind.Wait, Number = waits ? 0 : 1 }));
        wait.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        party.AddChild(wait);

        foreach (StopInfo to in services.Catalog.Stops.Where(known => known.Kind == here.Kind && known.Id != here.Id))
        {
            string? barred = state.Barred(to);
            bool skiff = here.Back == to.Id;
            string cost = skiff ? "Free." : to.Tokens > 0 ? $"{to.Tokens} {services.Catalog.Items[to.Token ?? ""].Name.InSentence.Counted(to.Tokens)}." : "";

            if (barred == "Not open yet.")
            {
                continue;
            }

            HBoxContainer row = Entry(page, here.Kind == StopKind.Ferry ? "ferry_post" : "caravan_wagon", $"{to.Name}. {(barred ?? cost)}".TrimEnd());

            if (barred is null && !skiff)
            {
                Cost(row, state, state.FareTo(to, services.Catalog.FareOff(state.World)));
            }

            Button go = services.Ui.Button("Go", () => send(new PlayerCommand { Kind = CommandKind.Ride, Text = to.Id }));
            int fare = skiff ? 0 : state.FareTo(to, services.Catalog.FareOff(state.World));
            Bar(go, barred ?? (!skiff && !service.Running ? service.Words
                : world.Money < fare ? "Not enough gold."
                : !skiff && to.Tokens > 0 && self.Inventory.CountOf(to.Token ?? "") < to.Tokens ? "Not in your pack."
                : null));
            go.SizeFlagsVertical = SizeFlags.ShrinkCenter;
            row.AddChild(go);
        }

        if (here.Errand is { } errand && world.Total("errand_" + here.Id) == 0)
        {
            HBoxContainer row = Entry(page, "item_" + errand.Item, $"{(here.Keeper ?? "").Split(' ')[0]} asks for {errand.Count} {services.Catalog.Items[errand.Item].Name.InSentence.Counted(errand.Count)}.");
            Button hand = services.Ui.Button("Give", () => send(new PlayerCommand { Kind = CommandKind.Deliver }));
            Bar(hand, self.Inventory.CountOf(errand.Item) < errand.Count ? "Not in your pack." : null);
            hand.SizeFlagsVertical = SizeFlags.ShrinkCenter;
            row.AddChild(hand);
        }

        if (services.Catalog.Stalls.TryGetValue(here.Id, out IReadOnlyList<ShopItem>? wares))
        {
            foreach (ShopItem ware in wares)
            {
                HBoxContainer row = Entry(page, "item_" + ware.Item, $"{services.Catalog.Items[ware.Item].Name}{(ware.Count > 1 ? $" x{ware.Count}" : "")}");
                Cost(row, state, ware.Price);
                Button buy = services.Ui.Button("Buy", () => send(new PlayerCommand { Kind = CommandKind.Buy, Target = here.Id, Text = ware.Item }));
                Bar(buy, world.Money < ware.Price ? "Not enough gold." : !self.Inventory.HasRoom(services.Catalog.Items[ware.Item]) ? "Your pack is full." : null);
                buy.SizeFlagsVertical = SizeFlags.ShrinkCenter;
                row.AddChild(buy);
            }
        }
    }
}
