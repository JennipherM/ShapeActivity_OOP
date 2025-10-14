using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeApp
{
    abstract class Shape
    {
        public int numOfEdges;
        public int numOfVertices;
        public string nameOfShape;

        public abstract float areaOfShape();

        public void printName()
        {
            Console.WriteLine($"Shape name = {nameOfShape}");
        }



    }
}
