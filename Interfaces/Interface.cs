namespace library.Interfaces;

public interface Interface<T> where T : class
{
    void add(T entity);
}