using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace week5.InventoryManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //create a dictionary to hold inventory items
            Dictionary<int, string> inventory = new Dictionary<int, string>();
            bool usingInventory = true;
            while (usingInventory)
            {
                //clear console
                Console.Clear();
                int repeat = 1;
                //display menu
                Console.WriteLine("Inventory Management System\n1. Add an item\n2. Remove an item\n3. Update quantity of an item" +
                    "\n4. View all items\n5. Search for an item by name\n6. Exit");
                Console.Write("Enter your choice: ");
                try
                {
                    int choice = int.Parse(Console.ReadLine());
                    switch (choice)
                {
                    case 1:
                        Console.Write("Enter the item's name: ");
                        string itemName = Console.ReadLine();
                            if (inventory.ContainsValue(itemName))
                            {
                                Console.WriteLine("Item already exists.");
                                Console.ReadKey();
                                continue;
                            }
                        Console.Write("Enter how many items there are: ");
                        int itemQuantity = int.Parse(Console.ReadLine());
                        inventory.Add(itemQuantity, itemName);
                        break;

                    case 2:
                        Console.Write("Enter the name of the item you want to remove: ");
                        string removeItem = Console.ReadLine();
                        if (inventory.ContainsValue(removeItem))
                        {
                            var itemToRemove = inventory.FirstOrDefault(x => x.Value == removeItem);
                            inventory.Remove(itemToRemove.Key);
                        }
                        else
                        {
                            Console.WriteLine("Item not found.");
                            Console.ReadKey();
                        }
                        break;
                    case 3:
                        //update quantity
                        Console.Write("Enter the name of the item you want to update: ");
                        string updateItem = Console.ReadLine();
                        if (inventory.ContainsValue(updateItem))
                        {
                            var itemToUpdate = inventory.FirstOrDefault(x => x.Value == updateItem);
                            Console.Write("Enter the new quantity: ");
                            int newQuantity = int.Parse(Console.ReadLine());
                            inventory.Remove(itemToUpdate.Key);
                            inventory.Add(newQuantity, updateItem);
                        }
                        else
                        {
                            Console.WriteLine("Item not found.");
                            Console.ReadKey();
                        }
                        break;
                    case 4:
                        Console.WriteLine("Inventory Items:");
                        foreach (var item in inventory)
                        {
                            Console.WriteLine($"{repeat}. {item.Value}, Quantity: {item.Key}");
                            repeat++;
                        }
                        Console.ReadKey();
                        break;
                    case 5:
                        Console.Write("Enter the name of the item you are looking for: ");
                        string searchItem = Console.ReadLine();
                            if (inventory.ContainsValue(searchItem))
                            {
                                var foundItem = inventory.FirstOrDefault(x => x.Value == searchItem);
                                Console.WriteLine($"Item found: {foundItem.Value}, Quantity: {foundItem.Key}");
                            }
                            else
                            {
                                Console.WriteLine("Item not found.");
                            }
                        Console.ReadKey();
                        break;
                    case 6:
                        usingInventory = false;
                        break;
                    }
                }                
                catch (FormatException)
                {
                    Console.WriteLine("Invalid input. Please enter a number between 1 and 5.");
                    Console.ReadKey();
                    continue;
                }

            }
        }
    }
}
