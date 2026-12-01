using System;

using JobApplicationTracker.Models;
namespace JobApplicationTracker.Data;

public class DataStore<T> where T : class,IEntity
{
    private Dictionary<int, T> Items { get; set; } = new();
    private int nextId = 1;

    public void Add(T item)
    {
        if (item == null)
        {
            throw new ArgumentNullException(nameof(item), "Item cannot be null.");
        }
        item.Id= nextId++;
        Items.Add(item.Id, item);
       
    }

    public bool Update(T update)
    {
        if (update == null)
        {
            throw new ArgumentNullException(nameof(update), "Update cannot be null.");
        }
        
        if (Items.ContainsKey(update.Id))
        {
            Items[update.Id] = update;
            return true;
        }
        return false;
        
    }

    public void Remove(int id)=>Items.Remove(id);
    
    public T? GetById(int id)
    {
        if(!Items.ContainsKey(id))
        {
            return null;
        }
        return Items[id];

    }

    public IEnumerable<T> GetAll(){
        return new List<T>(Items.Values); 
    }

    public List<T> Find(Predicate<T> predicate)
    {
        List<T> Result=new List<T>();

        foreach(T Item in Items.Values)
        {
            if(predicate(Item))
            Result.Add(Item);
        }

        return Result;
    }

     public List<T>  Sort(Comparison<T> comparison)
    {
            List<T> Result = new List<T>(Items.Values);
      for (int i = 1; i < Result.Count; i++)
    {
        T key = Result[i];
        int j = i - 1;
        while (j >= 0 && comparison(Result[j], key) > 0)
        {
            Result[j + 1] = Result[j];
            j--;
        }
        Result[j + 1] = key;
    }
        return Result;
    }

}

