using CsvHelper;

namespace Nestly.Seeder.Csv;

/// <summary>
/// One row of the dataset, exactly as published: every column a string, nothing parsed.
/// </summary>
/// <remarks>
/// Keeping the file's shape separate from the domain model means the mapping is one testable
/// step -- and that a change to the upstream column names shows up as a compile error in one
/// file rather than as silently empty fields spread across the seeder.
/// </remarks>
[CsvRecord]
internal sealed partial record ListingCsvRow
{
    [CsvColumn("id")]
    public string Id { get; init; } = string.Empty;

    [CsvColumn("name")]
    public string Name { get; init; } = string.Empty;

    [CsvColumn("description")]
    public string Description { get; init; } = string.Empty;

    [CsvColumn("neighbourhood_cleansed")]
    public string Neighborhood { get; init; } = string.Empty;

    [CsvColumn("neighbourhood_group_cleansed")]
    public string Borough { get; init; } = string.Empty;

    [CsvColumn("latitude")]
    public string Latitude { get; init; } = string.Empty;

    [CsvColumn("longitude")]
    public string Longitude { get; init; } = string.Empty;

    [CsvColumn("property_type")]
    public string PropertyType { get; init; } = string.Empty;

    [CsvColumn("room_type")]
    public string RoomType { get; init; } = string.Empty;

    [CsvColumn("accommodates")]
    public string Accommodates { get; init; } = string.Empty;

    [CsvColumn("bathrooms_text")]
    public string BathroomsText { get; init; } = string.Empty;

    [CsvColumn("bedrooms")]
    public string Bedrooms { get; init; } = string.Empty;

    [CsvColumn("amenities")]
    public string Amenities { get; init; } = string.Empty;

    [CsvColumn("price")]
    public string Price { get; init; } = string.Empty;

    [CsvColumn("minimum_nights")]
    public string MinimumNights { get; init; } = string.Empty;

    [CsvColumn("review_scores_rating")]
    public string ReviewScore { get; init; } = string.Empty;

    [CsvColumn("last_review")]
    public string LastReview { get; init; } = string.Empty;
}
