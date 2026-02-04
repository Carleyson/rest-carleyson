namespace RestASPNETcarleyson.Data.Converter.Contratc
{
    public interface IParser<O, D>
    {
        D Parse(O origin);
        List<D> ParseList(List<O> origin);
    
    }
}
