using System.Collections.Generic;
using UnityEngine;

public class GA_DropItem : MonoBehaviour
{
    public List<DropTableElement> dropTable;
    public float throwForce = 1000.0f;


    public void DropItem()
    {
        GameObject item = Instantiate<GameObject>(ChooseItemToDrop(), transform.position, transform.rotation);
        
        // Throw item up in the air
        Rigidbody itemRb = item.GetComponent<Rigidbody>();
        if (itemRb != null)
        {
            itemRb.AddForce( (Vector3.up * throwForce) + (transform.forward * throwForce/2)  );
        }

    }

    public GameObject ChooseItemToDrop()
    {
        // Create an array to hold the cumumative densities - it is parallel to the drop table, so it is the same length!
        float[] CDA = new float[dropTable.Count];

        // Start with a density of 0
        float cumulativeDensity = 0;

        // Iterate through the drop table
        for (int i = 0; i < dropTable.Count; i++)
        {
            // Add the density of the next item to the total
            cumulativeDensity += dropTable[i].weight;

            // Store that in the CDA
            CDA[i] = cumulativeDensity;
        }

        // Choose a random number less than the total density
        float randomValue = Random.Range(0, cumulativeDensity);

        // Find the value in the CDA 
        // Find where that value is in the CDA ( Faster Way! )
        int selectedIndex = System.Array.BinarySearch(CDA, randomValue);

        if (selectedIndex < 0)
        {
            // Use the bitwise NOT to find one index higher
            selectedIndex = ~selectedIndex;
        }

        // Now, we can send back the object at our selected index
        return dropTable[selectedIndex].item;

    }

    [System.Serializable]
    public struct DropTableElement
    {
        public GameObject item;
        public int weight;
    }
}
