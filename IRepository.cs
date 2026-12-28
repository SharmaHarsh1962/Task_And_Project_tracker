using System.Collections.Generic;

namespace Task_And_Project_tracker
{
    public interface IRepository<T>
    {
        List<T> Load();
        void Save(List<T> items);
    }
}