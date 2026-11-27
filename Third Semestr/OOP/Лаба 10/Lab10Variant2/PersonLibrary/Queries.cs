using System.Collections;

namespace PersonLibrary
{
    public static class Queries
    {
        public static string GetNamesByExperience(IEnumerable people, int minExperience)
        {
            string result = "";
            foreach (Person person in people)
            {
                if (person is Employee && ((Employee)person).Experience >= minExperience)
                    result = AddName(result, person.Name);
            }
            return result;
        }

        public static string GetWorkersByWorkshop(IEnumerable people, int workshop)
        {
            string result = "";
            foreach (Person person in people)
            {
                Worker worker = person as Worker;
                if (worker != null && worker.Workshop == workshop)
                    result = AddName(result, worker.Name);
            }
            return result;
        }

        public static int CountEngineers(IEnumerable people, string department)
        {
            int count = 0;
            foreach (Person person in people)
            {
                if (person.GetType() == typeof(Engineer) && ((Engineer)person).Department == department)
                    count++;
            }
            return count;
        }

        private static string AddName(string result, string name)
        {
            if (result == "")
                return name;
            return result + ", " + name;
        }
    }
}
