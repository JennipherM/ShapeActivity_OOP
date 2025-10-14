using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeApp
{
    class Square : Shape
    {
        private float edgeLength;

        public Square(float EdgeLength)
        {
            edgeLength = EdgeLength;
            nameOfShape = "Square";
        }
        public override float areaOfShape()
        {
            float output = edgeLength * edgeLength;

            return output;
        }
    }
}
