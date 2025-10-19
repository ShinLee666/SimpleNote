using System;
using System.Collections.ObjectModel;
using System.IO;
using Microsoft.Data.Sqlite;
using 简易便签.Models;

namespace 简易便签.Services;

public class DatabaseService
{
    private readonly string _dbName = "SimpleNotes.db";

    public DatabaseService()
    {
        InitializeDatabase();
    }

    /// <summary>
    /// 初始化数据库
    /// </summary>
    private void InitializeDatabase()
    {
        if (!File.Exists(_dbName))
        {
            File.Create(_dbName).Close();
        }

        using var connection = new SqliteConnection($"Data Source={_dbName}");
        connection.Open();
        var command = connection.CreateCommand();
        command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Notes (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Guid TEXT NOT NULL,
                    Name TEXT NOT NULL,
                    Content TEXT NOT NULL,
                    CreateTime DATETIME NOT NULL,
                    UpdateTime DATETIME NOT NULL
                )";
        command.ExecuteNonQuery();
    }
    /// <summary>
    /// 添加一个note
    /// </summary>
    /// <param name="note"></param>
    /// <returns></returns>
    public int AddNote(NoteModel note)
    {
        using var connection = new SqliteConnection($"Data Source={_dbName}");
        connection.Open();
        var command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO Notes (Guid, Name, Content, CreateTime, UpdateTime) VALUES ($guid, $name, $content, $createTime, $updateTime)";
        command.Parameters.AddWithValue("$guid", note.Id.ToString());
        command.Parameters.AddWithValue("$name", note.Name);
        command.Parameters.AddWithValue("$content", note.Content);
        command.Parameters.AddWithValue("$createTime", note.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"));
        command.Parameters.AddWithValue("$updateTime", note.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss"));
        return command.ExecuteNonQuery();
    }
    /// <summary>
    /// 删除一个note
    /// </summary>
    /// <param name="guid"></param>
    /// <returns></returns>
    public int RemoveNote(Guid guid)
    {
        using var connection = new SqliteConnection($"Data Source={_dbName}");
        connection.Open();
        var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Notes WHERE Guid = $guid";
        command.Parameters.AddWithValue("$guid", guid.ToString());
        return command.ExecuteNonQuery();
    }
    /// <summary>
    /// 修改一个note
    /// </summary>
    /// <param name="guid"></param>
    /// <param name="note"></param>
    /// <returns></returns>
    public int UpdateNote(Guid guid, NoteModel note)
    {
        using var connection = new SqliteConnection($"Data Source={_dbName}");
        connection.Open();
        var command = connection.CreateCommand();
        command.CommandText = "UPDATE Notes SET Name = $name, Content = $content, UpdateTime = $updateTime WHERE Guid = $guid";
        command.Parameters.AddWithValue("$guid", guid.ToString());
        command.Parameters.AddWithValue("$name", note.Name);
        command.Parameters.AddWithValue("$content", note.Content);
        command.Parameters.AddWithValue("$updateTime", note.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss"));
        return command.ExecuteNonQuery();
    }

    public ObservableCollection<NoteModel> LoadNotes()
    {
        using var connection = new SqliteConnection($"Data Source={_dbName}");
        connection.Open();
        var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM Notes";
        using var reader = command.ExecuteReader();
        var noteModelCollection = new ObservableCollection<NoteModel>();
        while (reader.Read())
        {
            var noteModel = new NoteModel();
            noteModel.Id = Guid.Parse(reader["Guid"].ToString()!);
            noteModel.Name = reader["Name"].ToString();
            noteModel.Content = reader["Content"].ToString();
            noteModel.CreateTime = DateTime.Parse(reader["CreateTime"].ToString()!);
            noteModel.UpdateTime = DateTime.Parse(reader["UpdateTime"].ToString()!);
            noteModelCollection.Add(noteModel);
        }
        return noteModelCollection;
    }
}