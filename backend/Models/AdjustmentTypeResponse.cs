package backend.Models;

using System;

public class AdjustmentTypeResponse
{
    public int Id { get; private set; }
    public string Description { get; private set; }

    public AdjustmentTypeResponse(int id, string description)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Id must be a positive integer.", nameof(id));
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("Description cannot be null or empty.", nameof(description));
        }

        Id = id;
        Description = description;
    }
}