using System;
using System.Collections.Generic;

namespace GildedRoseKata;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("OMGHAI!");

        IList<Item> items = new List<Item>
        {
            new Item {Name = "Sulfuras, Hand of Ragnaros", SellIn = 2, Quality = 10},
            new Item {Name = "Some other Item", SellIn = 2, Quality = 10},
            new Item {Name = "", SellIn = 2, Quality = 10},
            new Item {Name = "Aged Brie", SellIn = 2, Quality = 0},
            new Item {Name = "Backstage passes to a TAFKAL80ETC concert", SellIn = 2, Quality = 0},
            new Item {Name = "Backstage passes to a TAFKAL80ETC concert", SellIn = 12, Quality = 0},
            new Item {Name = "Backstage passes to a TAFKAL80ETC concert", SellIn = 2, Quality = 30},
        };

        var app = new GildedRose(items);

        int days = 2;
        if (args.Length > 0)
        {
            days = int.Parse(args[0]) + 1;
        }

        for (var i = 0; i < days; i++)
        {
            Console.WriteLine("-------- day " + i + " --------");
            Console.WriteLine("name, sellIn, quality");
            for (var j = 0; j < items.Count; j++)
            {
                Console.WriteLine(items[j].Name + ", " + items[j].SellIn + ", " + items[j].Quality);
            }
            Console.WriteLine("");
            app.UpdateQuality();
        }
    }
}