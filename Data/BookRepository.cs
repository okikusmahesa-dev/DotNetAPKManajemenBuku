using Dapper;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Models;

public class BookRepository
{
    private readonly DapperContext _context;

    public BookRepository(DapperContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<IEnumerable<Book>> GetAllAsync()
    {
        var query = "SELECT * FROM Books";

        using var conn = (SqlConnection)_context.CreateConnection();
        await conn.OpenAsync();
        return await conn.QueryAsync<Book>(query);
    }

    public async Task AddAsync(Book book)
    {
        var query = @"
            INSERT INTO Books (Title, Author, ISBN, PublicationYear, Genre) 
            VALUES (@Title, @Author, @ISBN, @PublicationYear, @Genre)";

        using var conn = _context.CreateConnection();
        await conn.ExecuteAsync(query, book);
        Console.WriteLine("✅ Book berhasil disimpan.");
    }

    public async Task<Book> GetByIdAsync(int id)
    {
        var query = "SELECT * FROM Books WHERE Id = @Id";

        using var conn = _context.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<Book>(query, new { Id = id });
    }

    public async Task UpdateAsync(Book book)
    {
        var query = @"
            UPDATE Books SET 
                Title = @Title,
                Author = @Author,
                ISBN = @ISBN,
                PublicationYear = @PublicationYear,
                Genre = @Genre
            WHERE Id = @Id";

        using var conn = _context.CreateConnection();
        await conn.ExecuteAsync(query, book);
    }

    public async Task DeleteAsync(int id)
    {
        var query = "DELETE FROM Books WHERE Id = @Id";
        using var conn = _context.CreateConnection();
        await conn.ExecuteAsync(query, new { Id = id });
    }
}
