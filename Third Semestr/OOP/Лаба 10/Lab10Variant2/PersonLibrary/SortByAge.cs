using System.Collections;

namespace PersonLibrary
{
    public class SortByAge : IComparer
    {
        public int Compare(object first, object second)
        {
            return ((Person)first).Age - ((Person)second).Age;
        }
    }
}
