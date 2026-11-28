using System.Text.Json;
using System.Text.Json.Stream;
using UnitTests.Tests.Readers.System.Text.Json.Models;
using JsonReader = System.Text.Json.Stream.Utf8JsonAsyncStreamReader;

namespace UnitTests.Tests.Readers.System.Text.Json;

/// <summary>
/// Comprehensive tests for the <see cref="System.Text.Json.Stream.Utf8JsonAsyncStreamReader"/> class functionality.
/// </summary>
[Collection("Sequential")]
public class Utf8JsonAsyncStreamReader
{
    /// <summary>
    /// Test DateTime value used across multiple tests.
    /// </summary>
    private static readonly DateTime testDateTime = new(2022, 09, 01, 11, 12, 13);
    
    /// <summary>
    /// Test DateTimeOffset value used across multiple tests.
    /// </summary>
    private static readonly DateTimeOffset testDateTimeOffset = new DateTimeOffset(testDateTime, new TimeSpan(0, 30, 0));
    
    /// <summary>
    /// Test Guid value used across multiple tests.
    /// </summary>
    private static readonly Guid testGuid = Guid.NewGuid();

    /// <summary>
    /// JSON string containing various property types for testing.
    /// </summary>
    private readonly string jsonProperties = JsonSerializer.Serialize
    (
        new
        {
            IntPositive = int.MaxValue,
            IntNegative = int.MinValue,
            LongPositive = long.MaxValue,
            LongNegative = long.MinValue,
            ShortPositive = short.MaxValue,
            ShortNegative = short.MinValue,
            FloatPositive = float.MaxValue,
            FloatNegative = float.MinValue,
            DoublePositive = double.MaxValue,
            DoubleNegative = double.MinValue,
            BoolValue = true,
            StringValue = "this is a string",
            DateTimeValue = testDateTime,
            DateTimeOffsetValue = testDateTimeOffset,
            GuidValue = testGuid
        }
    );

    /// <summary>
    /// JSON string containing various property types using camelCase naming for testing.
    /// </summary>
    private readonly string jsonPropertiesCamelCase = JsonSerializer.Serialize
    (
        new
        {
            IntPositive = int.MaxValue,
            IntNegative = int.MinValue,
            LongPositive = long.MaxValue,
            LongNegative = long.MinValue,
            ShortPositive = short.MaxValue,
            ShortNegative = short.MinValue,
            FloatPositive = float.MaxValue,
            FloatNegative = float.MinValue,
            DoublePositive = double.MaxValue,
            DoubleNegative = double.MinValue,
            BoolValue = true,
            StringValue = "this is a string",
            DateTimeValue = testDateTime,
            DateTimeOffsetValue = testDateTimeOffset,
            GuidValue = testGuid
        }, new JsonSerializerOptions() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }
    );

    /// <summary>
    /// JSON string containing an object with a collection property for testing.
    /// </summary>
    private readonly string jsonCollection = JsonSerializer.Serialize
    (
        new
        {
            IntPositive = int.MaxValue,
            ListItems = new List<string>
            {
                "item 1",
                "item 2",
                "item 3"
            }
        }
    );

    /// <summary>
    /// Tests reading JSON properties sequentially and verifying token types and values.
    /// </summary>
    [Fact]
    async Task Json_Property()
    {
        MemoryStream stream = new(Encoding.UTF8.GetBytes(jsonProperties));
        JsonReader reader = new(stream); // System.Text.Json.Utf8JsonAsyncStreamReader

        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.StartObject);

        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.PropertyName);
        reader.Value.ShouldBe("IntPositive");
        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.Number);
        ((int)reader.Value!).ShouldBe(int.MaxValue);
        reader.GetInt32().ShouldBe(int.MaxValue);

        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.PropertyName);
        reader.Value.ShouldBe("IntNegative");
        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.Number);
        ((int)reader.Value!).ShouldBe(int.MinValue);
        reader.GetInt32().ShouldBe(int.MinValue);

        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.PropertyName);
        reader.Value.ShouldBe("LongPositive");
        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.Number);
        ((long)reader.Value!).ShouldBe(long.MaxValue);
        reader.GetInt64().ShouldBe(long.MaxValue);

        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.PropertyName);
        reader.Value.ShouldBe("LongNegative");
        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.Number);
        ((long)reader.Value!).ShouldBe(long.MinValue);
        reader.GetInt64().ShouldBe(long.MinValue);

        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.PropertyName);
        reader.Value.ShouldBe("ShortPositive");
        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.Number);
        ((short)reader.Value!).ShouldBe(short.MaxValue);
        reader.GetInt16().ShouldBe(short.MaxValue);

        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.PropertyName);
        reader.Value.ShouldBe("ShortNegative");
        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.Number);
        ((short)reader.Value!).ShouldBe(short.MinValue);
        reader.GetInt16().ShouldBe(short.MinValue);

        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.PropertyName);
        reader.Value.ShouldBe("FloatPositive");
        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.Number);
        float.Parse(reader.Value.ToString()!).ShouldBe(float.MaxValue, 0.01F);
        reader.GetSingle().ShouldBe(float.MaxValue, 0.01F);

        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.PropertyName);
        reader.Value.ShouldBe("FloatNegative");
        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.Number);
        float.Parse(reader.Value.ToString()!).ShouldBe(float.MinValue, 0.01F);
        reader.GetSingle().ShouldBe(float.MinValue, 0.01F);

        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.PropertyName);
        reader.Value.ShouldBe("DoublePositive");
        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.Number);
        double.Parse(reader.Value.ToString()!).ShouldBe(double.MaxValue, 0.01D);
        reader.GetDouble().ShouldBe(double.MaxValue, 0.01D);

        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.PropertyName);
        reader.Value.ShouldBe("DoubleNegative");
        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.Number);
        double.Parse(reader.Value.ToString()!).ShouldBe(double.MinValue, 0.01D);
        reader.GetDouble().ShouldBe(double.MinValue, 0.01D);

        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.PropertyName);
        reader.Value.ShouldBe("BoolValue");
        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.True);
        ((bool)reader.Value!).ShouldBe(true);
        reader.GetBoolean().ShouldBe(true);

        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.PropertyName);
        reader.Value.ShouldBe("StringValue");
        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.String);
        reader.Value!.ShouldBe("this is a string");
        reader.GetString().ShouldBe("this is a string");

        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.PropertyName);
        reader.Value.ShouldBe("DateTimeValue");
        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.String);
        DateTime.Parse(reader.Value.ToString()!).ShouldBe(testDateTime);
        reader.GetDateTime().ShouldBe(testDateTime);

        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.PropertyName);
        reader.Value.ShouldBe("DateTimeOffsetValue");
        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.String);
        DateTimeOffset.Parse(reader.GetString()!).ShouldBe(testDateTimeOffset);
        reader.GetDateTimeOffset().ShouldBe(testDateTimeOffset);

        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.PropertyName);
        reader.Value.ShouldBe("GuidValue");
        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.String);
        reader.GetString().ShouldBe(testGuid.ToString());
        reader.Value!.ShouldBe(testGuid.ToString());
        reader.GetGuid().ShouldBe(testGuid);

        bool readResult = await reader.ReadAsync();
        readResult.ShouldBeFalse(); // end of the json graph?
        reader.TokenType.ShouldBe(JsonTokenType.EndObject);

        // trying to read past the end of the json graph
        readResult = await reader.ReadAsync();
        readResult.ShouldBeFalse();
        reader.TokenType.ShouldBe(JsonTokenType.None);
    }

    /// <summary>
    /// Tests reading JSON collections (arrays) and verifying token types and values.
    /// </summary>
    [Fact]
    async Task Json_Collection()
    {
        MemoryStream stream = new(Encoding.UTF8.GetBytes(jsonCollection));
        JsonReader reader = new(stream); // System.Text.Json.Utf8JsonAsyncStreamReader

        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.StartObject);

        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.PropertyName);
        reader.Value.ShouldBe("IntPositive");
        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.Number);
        ((int)reader.Value!).ShouldBe(int.MaxValue);

        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.PropertyName);
        reader.Value.ShouldBe("ListItems");

        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.StartArray);

        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.String);
        reader.Value!.ShouldBe("item 1");

        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.String);
        reader.Value!.ShouldBe("item 2");

        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.String);
        reader.Value!.ShouldBe("item 3");

        await reader.ReadAsync();
        reader.TokenType.ShouldBe(JsonTokenType.EndArray);

        bool readResult2 = await reader.ReadAsync();
        readResult2.ShouldBeFalse(); // end of the json graph?
        reader.TokenType.ShouldBe(JsonTokenType.EndObject);

        // trying to read past the end of the json graph
        bool readResult3 = await reader.ReadAsync();
        readResult3.ShouldBeFalse();
        reader.TokenType.ShouldBe(JsonTokenType.None);
    }

    /// <summary>
    /// Tests deserializing JSON into a strongly-typed object with various property types.
    /// </summary>
    [Fact]
    async Task Deserialize_Property()
    {
        MemoryStream stream = new(Encoding.UTF8.GetBytes(jsonProperties));
        JsonReader reader = new(stream); // System.Text.Json.Utf8JsonAsyncStreamReader

        JsonPropertyObject? result = await reader.DeserializeAsync<JsonPropertyObject>();

        result!.IntPositive.ShouldBe(int.MaxValue);
        result.IntNegative.ShouldBe(int.MinValue);
        result.LongPositive.ShouldBe(long.MaxValue);
        result.LongNegative.ShouldBe(long.MinValue);
        result.ShortPositive.ShouldBe(short.MaxValue);
        result.ShortNegative.ShouldBe(short.MinValue);
        result.FloatPositive.ShouldNotBeNull().ShouldBe(float.MaxValue, 0.01F);
        result.FloatNegative.ShouldNotBeNull().ShouldBe(float.MinValue, 0.01F);
        result.DoublePositive.ShouldNotBeNull().ShouldBe(double.MaxValue, 0.01F);
        result.DoubleNegative.ShouldNotBeNull().ShouldBe(double.MinValue, 0.01F);
        result.BoolValue.ShouldBe(true);
        result.StringValue.ShouldBe("this is a string");
        result.DateTimeValue.ShouldBe(new DateTime(2022, 09, 01, 11, 12, 13));
    }

    /// <summary>
    /// Tests deserializing JSON with camelCase property naming into a strongly-typed object.
    /// </summary>
    [Fact]
    async Task Deserialize_Property_CamelCase()
    {
        MemoryStream stream = new(Encoding.UTF8.GetBytes(jsonPropertiesCamelCase));
        JsonReader reader = new(stream); // System.Text.Json.Utf8JsonAsyncStreamReader

        JsonPropertyObject? result = await reader.DeserializeAsync<JsonPropertyObject>(new JsonSerializerOptions()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        result!.IntPositive.ShouldBe(int.MaxValue);
        result.IntNegative.ShouldBe(int.MinValue);
        result.LongPositive.ShouldBe(long.MaxValue);
        result.LongNegative.ShouldBe(long.MinValue);
        result.ShortPositive.ShouldBe(short.MaxValue);
        result.ShortNegative.ShouldBe(short.MinValue);
        result.FloatPositive.ShouldNotBeNull().ShouldBe(float.MaxValue, 0.01F);
        result.FloatNegative.ShouldNotBeNull().ShouldBe(float.MinValue, 0.01F);
        result.DoublePositive.ShouldNotBeNull().ShouldBe(double.MaxValue, 0.01F);
        result.DoubleNegative.ShouldNotBeNull().ShouldBe(double.MinValue, 0.01F);
        result.BoolValue.ShouldBe(true);
        result.StringValue.ShouldBe("this is a string");
        result.DateTimeValue.ShouldBe(new DateTime(2022, 09, 01, 11, 12, 13));
    }

    /// <summary>
    /// Tests deserializing JSON containing collections into a strongly-typed object.
    /// </summary>
    [Fact]
    async Task Deserialize_Collection()
    {
        MemoryStream stream = new(Encoding.UTF8.GetBytes(jsonCollection));
        JsonReader reader = new(stream); // System.Text.Json.Utf8JsonAsyncStreamReader

        JsonCollectionObject? result = await reader.DeserializeAsync<JsonCollectionObject>();

        result!.IntPositive.ShouldBe(int.MaxValue);

        result.ListItems!.Count.ShouldBe(3);
        result.ListItems[0].ShouldBe("item 1");
        result.ListItems[1].ShouldBe("item 2");
        result.ListItems[2].ShouldBe("item 3");
    }
}