using RestASPNETcarleyson.Data.DTO.V1;
using RestASPNETcarleyson.Model;

namespace RestASPNETcarleyson.Services
{
    public interface IBookService
    {
        BookDTO Create(BookDTO book);
        BookDTO FindById(long id);
        List<BookDTO> FindAll();
        BookDTO Update(BookDTO book);
        void Delete(long id);
    }
}
