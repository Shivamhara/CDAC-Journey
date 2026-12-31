using _29Demo_CompanyAttrLib;
using System.ComponentModel.DataAnnotations;
namespace _30Demo_Emplib
{
    [Serializable]
    [Company(CompanyName = "BVS")]
    public class Emp
    {
        private int _Id;
        private string _Name;
        private string _Address;

        [DeveloperAttrribute(DeveloperName = "Pranav")]
        public string Address
        {
            get { return _Address; }
            set { _Address = value; }
        }

        [DeveloperAttrribute(DeveloperName = "Shivam")]
        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }
        [DeveloperAttrribute(DeveloperName = "Adheesh")]
        public int Id
        {
            get { return _Id; }
            set { _Id = value; }
        }

    }
}
