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
