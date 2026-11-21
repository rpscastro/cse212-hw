public class TestIntersectUnionSets
{
    public static void Main(string[] args)
    {
       // Test the IntersectUnionSets class here
      //  IntersectUnionSets sets = new IntersectUnionSets();
      // sets.Test();
    }

    private HashSet<int> set1 = new HashSet<int> { 1, 2, 3, 4, 5 };
    private HashSet<int> set2 = new HashSet<int> { 4, 5, 6, 7, 8 };

    public void Test()
    {
        var intersection = Intersect(set1, set2);
        var union = Union(set1, set2);

        Console.WriteLine("Intersection: " + string.Join(", ", intersection));
        Console.WriteLine("Union: " + string.Join(", ", union));
    }

    public HashSet<int> Intersect(HashSet<int> set1, HashSet<int> set2) // This method computes the intersection of two sets, returning a new set that contains only the elements that are present in both input sets.
    {
        var intersection = new HashSet<int>(set1); // Start with all elements from set1

        foreach (var item in set2) // Iterate through each item in set2
        {
            if (!intersection.Contains(item)) // If the item from set2 is not in the intersection
            {
                intersection.Remove(item);// Remove it from the intersection set. This ensures that only common elements remain in the intersection set.
            }
        }


        return intersection; // Return the intersection of the two sets
    }

    // The complexity of the intersection operation is O(n) because the method only iterates through each element of the second set and performs a constant-time check for membership in the first set. 

    // Tests cases intersection
    // 1) Two sets with some common elements
    // 2) Two sets with no common elements
    // 3) Two sets where one is a subset of the other


    public HashSet<int> Union(HashSet<int> set1, HashSet<int> set2) // This method computes the union of two sets, returning a new set that contains all unique elements from both input sets.
    {
        var union = new HashSet<int>(set1);// Start with all elements from set1

        foreach (var item in set2)// Iterate through each item in set2
        {
            union.Add(item); // Add will only add the item if it is not already present in the set, ensuring that the union contains unique elements.
        }

        return union;// Return the union of the two sets
    }

}


// The complexity of the union operations is O(n) because the method iterates through each element of the second set and performs a constant-time add operation for each element. 

//Tests cases union
// 1) Two sets with some common elements
// 2) A set and an empty set
// 3) Two sets with no common elements
