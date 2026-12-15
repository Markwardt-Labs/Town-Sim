namespace Markwardt.TownSim;

/// <summary>The slot operations of an inventory, a fixed-size list where null is an empty slot.</summary>
internal static class InventoryExtensions
{
    extension(List<ItemStack?> slots)
    {
        /// <summary>Counts an item across all slots.</summary>
        /// <param name="item">The item.</param>
        /// <returns>The total.</returns>
        public int CountOf(string item)
            => slots.Sum(slot => slot?.Item == item ? slot.Count : 0);

        /// <summary>Gets whether the item would fit.</summary>
        /// <param name="info">The item.</param>
        /// <returns>True when there is a matching stack or an empty slot.</returns>
        public bool HasRoom(ItemInfo info)
            => slots.Any(slot => slot is null || (info.Stacks && slot.Item == info.Id));

        /// <summary>Tells whether something made would fit, counting the room that paying for it opens up.</summary>
        /// <param name="costs">What goes into it.</param>
        /// <param name="made">What comes out.</param>
        /// <returns>True when it fits as things are, or once the costs are paid.</returns>
        public bool HasRoomAfter(IReadOnlyDictionary<string, int> costs, ItemInfo made)
        {
            if (slots.HasRoom(made))
            {
                return true;
            }

            List<ItemStack?> after = [.. slots.Select(slot => slot is null ? null : new ItemStack { Item = slot.Item, Count = slot.Count })];
            return after.Pay(costs) && after.HasRoom(made);
        }

        /// <summary>Adds items to a matching stack or an empty slot.</summary>
        /// <param name="info">The item.</param>
        /// <param name="count">How many.</param>
        /// <returns>False, changing nothing, when they do not fit.</returns>
        public bool Add(ItemInfo info, int count = 1)
        {
            if (info.Stacks)
            {
                ItemStack? stack = slots.FirstOrDefault(slot => slot?.Item == info.Id);

                if (stack is not null)
                {
                    stack.Count += count;
                    return true;
                }
            }

            int empty = slots.IndexOf(null);

            if (empty < 0)
            {
                return false;
            }

            slots[empty] = new ItemStack { Item = info.Id, Count = count };
            return true;
        }

        /// <summary>Gathers like stacks together, then puts the slots from one onward in order of kind and name with the gaps last.</summary>
        /// <param name="items">Every item by identifier.</param>
        /// <param name="from">The first slot to put in order; those before it keep their places.</param>
        public void Tidy(IReadOnlyDictionary<string, ItemInfo> items, int from)
        {
            for (int index = slots.Count - 1; index > 0; index--)
            {
                if (slots[index] is { } stack && items[stack.Item].Stacks && slots.Take(index).FirstOrDefault(slot => slot?.Item == stack.Item) is { } first)
                {
                    first.Count += stack.Count;
                    slots[index] = null;
                }
            }

            List<ItemStack> ordered = [.. slots.Skip(from).OfType<ItemStack>()
                .OrderBy(stack => items[stack.Item].Kind)
                .ThenBy(stack => items[stack.Item].Name, StringComparer.Ordinal)];

            for (int index = from; index < slots.Count; index++)
            {
                slots[index] = index - from < ordered.Count ? ordered[index - from] : null;
            }
        }

        /// <summary>Tells whether a tool is already carried, as it is or in a better grade.</summary>
        /// <param name="tool">The tool.</param>
        /// <returns>Whether a second one would only be in the way.</returns>
        public bool CarriesTool(string tool)
            => slots.Any(slot => slot is not null && (slot.Item == tool || slot.Item.StartsWith(tool + "_", StringComparison.Ordinal)));

        /// <summary>Removes items, from the last slots first.</summary>
        /// <param name="item">The item.</param>
        /// <param name="count">How many.</param>
        /// <returns>False, changing nothing, when there are not enough.</returns>
        public bool Remove(string item, int count = 1)
        {
            if (slots.CountOf(item) < count)
            {
                return false;
            }

            for (int index = slots.Count - 1; index >= 0 && count > 0; index--)
            {
                if (slots[index] is { } slot && slot.Item == item)
                {
                    int taken = Math.Min(slot.Count, count);
                    slot.Count -= taken;
                    count -= taken;

                    if (slot.Count == 0)
                    {
                        slots[index] = null;
                    }
                }
            }

            return true;
        }

        /// <summary>Gets whether every one of the costs can be paid.</summary>
        /// <param name="costs">The items and counts.</param>
        /// <returns>True when all are present.</returns>
        public bool Covers(IReadOnlyDictionary<string, int> costs)
            => costs.All(cost => slots.CountOf(cost.Key) >= cost.Value);

        /// <summary>Pays the costs.</summary>
        /// <param name="costs">The items and counts.</param>
        /// <returns>False, changing nothing, when they cannot all be paid.</returns>
        public bool Pay(IReadOnlyDictionary<string, int> costs)
        {
            if (!slots.Covers(costs))
            {
                return false;
            }

            foreach ((string item, int count) in costs)
            {
                slots.Remove(item, count);
            }

            return true;
        }
    }
}
