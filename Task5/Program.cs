using System;
using System.Collections.Generic;
using Task5;

        var shapes = new List<Shape>
        {
            new Circle(2.5),
            new Rectangle(3,4),
            new Circle(1)
        };
        for (int i = 0;i <shapes.Count; i++)
        {
            Console.WriteLine($"Shape {i+1} area = {shapes[i].Area()}");
        }
