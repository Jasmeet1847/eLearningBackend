namespace Backend.Repositories.Teacher
{
    public interface ITeacherStudentRepository<T>
    {
        public IEnumerable<T> GetAll();
        public T GetById(Guid id);
        public bool Add(T entity);
        public bool Update(T entity);
        public bool Delete(T entity);

    }
}
