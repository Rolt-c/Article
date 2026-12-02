namespace ArticlProject.Data
{
    /// <summary>
    /// Generic repository contract. Write operations return 1 on success and 0 on failure.
    /// </summary>
    public interface IDataHelper<Table>
    {
        // Read
        List<Table> GetAllData();
        List<Table> GetDataByUser(string UserId);
        List<Table> Search(string SearchItem);
        Table? Find(int Id);

        // Write
        int Add(Table table);          // 1 = success, 0 = failure
        int Edit(int Id, Table table); // 1 = success, 0 = failure
        int Delete(int Id);            // 1 = success, 0 = failure
    }
}
