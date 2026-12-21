using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Soenneker.Extensions.String;

namespace Soenneker.Extensions.List.IdNamePair;

/// <summary>
/// A collection of helpful <see cref="IList{T}"/> extension methods for working with lists of
/// <see cref="Dtos.IdNamePair.IdNamePair"/> objects.
/// </summary>
public static class ListIdNamePairExtension
{
    /// <summary>
    /// Checks whether the list contains an object with the specified Id.
    /// </summary>
    /// <typeparam name="T">A type derived from <see cref="Dtos.IdNamePair.IdNamePair"/>.</typeparam>
    /// <param name="value">The list to search. If null or empty, returns false.</param>
    /// <param name="id">The Id to search for. If null or empty, returns false.</param>
    /// <returns><c>true</c> if any element's <c>Id</c> equals <paramref name="id"/> using ordinal comparison; otherwise <c>false</c>.</returns>
    /// <remarks>This method performs a linear search.</remarks>
    [Pure]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool ContainsId<T>(this IList<T>? value, string? id) where T : Dtos.IdNamePair.IdNamePair
    {
        if (value is null)
            return false;

        int count = value.Count;
        if (count == 0)
            return false;

        if (id.IsNullOrEmpty())
            return false;

        return HasId(value, id, count);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static ReadOnlySpan<T> GetItems<T>(IList<T> value)
    {
        if (value is T[] array)
            return array;
        if (value.GetType() == typeof(List<T>))
            return CollectionsMarshal.AsSpan((List<T>)value);
        return default;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool HasId<T>(IList<T> value, string id, int count) where T : Dtos.IdNamePair.IdNamePair
    {
        ReadOnlySpan<T> items = GetItems(value);
        if (!items.IsEmpty)
        {
            foreach (T item in items)
            {
                if (item.Id == id)
                    return true;
            }
            return false;
        }

        for (int i = 0; i < count; i++)
        {
            if (value[i].Id == id)
                return true;
        }

        return false;
    }

    /// <summary>
    /// Converts the list to a new list containing all Id values.
    /// </summary>
    /// <typeparam name="T">A type derived from <see cref="Dtos.IdNamePair.IdNamePair"/>.</typeparam>
    /// <param name="value">The source list. If null or empty, returns an empty list.</param>
    /// <returns>A new list containing the Ids in the same order as the source.</returns>
    [Pure]
    public static List<string> ToListOfIds<T>(this IList<T>? value) where T : Dtos.IdNamePair.IdNamePair
    {
        if (value is null)
            return [];

        int count = value.Count;
        if (count == 0)
            return [];

        var ids = new List<string>(count);

        ReadOnlySpan<T> items = GetItems(value);
        if (!items.IsEmpty)
        {
            foreach (T item in items)
                ids.Add(item.Id);
        }
        else
        {
            for (int i = 0; i < count; i++)
                ids.Add(value[i].Id);
        }

        return ids;
    }

    /// <summary>
    /// Converts the list to a new list containing Document Ids derived from each element's Id.
    /// </summary>
    /// <typeparam name="T">A type derived from <see cref="Dtos.IdNamePair.IdNamePair"/>.</typeparam>
    /// <param name="value">The source list. If null or empty, returns an empty list.</param>
    /// <returns>A new list containing Document Ids in the same order as the source.</returns>
    /// <remarks>
    /// This method assumes each Id can be split into a Document Id using <c>ToSplitIdRanges</c>.
    /// </remarks>
    [Pure]
    public static List<string> ToListOfDocumentIds<T>(this IList<T>? value) where T : Dtos.IdNamePair.IdNamePair
    {
        if (value is null)
            return [];

        int count = value.Count;
        if (count == 0)
            return [];

        var documentIds = new List<string>(count);

        ReadOnlySpan<T> items = GetItems(value);
        for (int i = 0; i < count; i++)
        {
            string id = (items.IsEmpty ? value[i] : items[i]).Id;
            documentIds.Add(id[id.ToSplitIdRanges().Document]);
        }

        return documentIds;
    }

    /// <summary>
    /// Lazily yields Document Ids derived from each element's Id.
    /// </summary>
    /// <typeparam name="T">A type derived from <see cref="Dtos.IdNamePair.IdNamePair"/>.</typeparam>
    /// <param name="value">The source list. Must not be null.</param>
    /// <returns>An enumerable yielding Document Ids.</returns>
    /// <remarks>
    /// This method uses an iterator block, which allocates an enumerator object per enumeration.
    /// Prefer <see cref="ToListOfDocumentIds{T}(IList{T}?)"/> or a copy-to pattern if you need zero allocations.
    /// </remarks>
    [Pure]
    public static IEnumerable<string> ToEnumerableOfDocumentIds<T>(this IList<T> value) where T : Dtos.IdNamePair.IdNamePair
    {
        if (value is null)
            throw new ArgumentNullException(nameof(value));

        for (int i = 0, count = value.Count; i < count; i++)
        {
            string id = value[i].Id;
            yield return id[id.ToSplitIdRanges().Document];
        }
    }

    /// <summary>
    /// Adds <paramref name="toAdd"/> to the list if no existing element has the same Id.
    /// </summary>
    /// <typeparam name="T">A type derived from <see cref="Dtos.IdNamePair.IdNamePair"/>.</typeparam>
    /// <param name="value">The target list. Must not be null.</param>
    /// <param name="toAdd">The element to add. Must not be null.</param>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="value"/> or <paramref name="toAdd"/> is null.</exception>
    public static void AddIfNotExists<T>(this IList<T> value, T toAdd) where T : Dtos.IdNamePair.IdNamePair
    {
        if (value is null)
            throw new ArgumentNullException(nameof(value));

        if (toAdd is null)
            throw new ArgumentNullException(nameof(toAdd));

        if (!HasId(value, toAdd.Id, value.Count))
            value.Add(toAdd);
    }

    /// <summary>
    /// Adds elements from <paramref name="toAddRange"/> that do not already exist in <paramref name="value"/> by Id.
    /// </summary>
    /// <typeparam name="T">A type derived from <see cref="Dtos.IdNamePair.IdNamePair"/>.</typeparam>
    /// <param name="value">The target list. Must not be null.</param>
    /// <param name="toAddRange">The source list. Must not be null.</param>
    /// <remarks>
    /// For small ranges, this uses linear scans (zero allocations).
    /// For larger ranges, it builds a hash set of existing Id strings to reduce comparisons.
    /// </remarks>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="value"/> or <paramref name="toAddRange"/> is null.</exception>
    public static void AddRangeIfNotExists<T>(this IList<T> value, IList<T> toAddRange) where T : Dtos.IdNamePair.IdNamePair
    {
        if (value is null)
            throw new ArgumentNullException(nameof(value));

        if (toAddRange is null)
            throw new ArgumentNullException(nameof(toAddRange));

        int addCount = toAddRange.Count;
        if (addCount == 0 || ReferenceEquals(value, toAddRange))
            return;

        int existingCount = value.Count;

        // Short additions cost less as scans than constructing a set of the entire destination.
        if (addCount <= 2 || existingCount + addCount <= 16 || (addCount <= 4 && value.GetType() == typeof(List<T>)))
        {
            for (int i = 0; i < addCount; i++)
            {
                T item = toAddRange[i];
                if (!HasId(value, item.Id, value.Count))
                    value.Add(item);
            }
            return;
        }

        ReadOnlySpan<T> existing = GetItems(value);
        ReadOnlySpan<T> incoming = value.GetType() == typeof(List<T>) ? GetItems(toAddRange) : default;

        // A refresh with the same IDs in the same order needs no membership index.
        if (!existing.IsEmpty && existing.Length == incoming.Length)
        {
            int matched = 0;
            while (matched < existing.Length && existing[matched].Id == incoming[matched].Id)
                matched++;
            if (matched == existing.Length)
                return;
        }

        var existingIds = new HashSet<string>(existingCount + addCount, StringComparer.Ordinal);
        for (int i = 0; i < existingCount; i++)
            existingIds.Add((existing.IsEmpty ? value[i] : existing[i]).Id);

        for (int i = 0; i < addCount; i++)
        {
            T newItem = incoming.IsEmpty ? toAddRange[i] : incoming[i];
            if (existingIds.Add(newItem.Id))
                value.Add(newItem);
        }
    }
}
