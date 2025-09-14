using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;

namespace FluentMigrator.Repl.Services;

public class PGliteParameterCollection : DbParameterCollection
{
    private readonly List<DbParameter> _parameters = new();

    public override int Add(object? value)
    {
        if (value is DbParameter parameter)
        {
            _parameters.Add(parameter);
            return _parameters.Count - 1;
        }
        throw new ArgumentException("Value must be of type DbParameter", nameof(value));
    }

    public override void AddRange(Array values)
    {
        foreach (var value in values)
        {
            Add(value);
        }
    }

    public override void Clear()
    {
        _parameters.Clear();
    }

    public override bool Contains(object? value)
    {
        return value is DbParameter parameter && _parameters.Contains(parameter);
    }

    public override bool Contains(string? value)
    {
        return _parameters.Any(p => p.ParameterName == value);
    }

    public override void CopyTo(Array array, int index)
    {
        ((ICollection)_parameters).CopyTo(array, index);
    }

    public override int Count => _parameters.Count;

    public override IEnumerator GetEnumerator()
    {
        return _parameters.GetEnumerator();
    }

    protected override DbParameter GetParameter(int index)
    {
        return _parameters[index];
    }

    protected override DbParameter GetParameter(string parameterName)
    {
        var parameter = _parameters.FirstOrDefault(p => p.ParameterName == parameterName);
        if (parameter == null)
            throw new IndexOutOfRangeException($"Parameter with name '{parameterName}' not found.");
        return parameter;
    }

    public override int IndexOf(object? value)
    {
        return value is DbParameter parameter ? _parameters.IndexOf(parameter) : -1;
    }

    public override int IndexOf(string? parameterName)
    {
        return _parameters.FindIndex(p => p.ParameterName == parameterName);
    }

    public override void Insert(int index, object? value)
    {
        if (value is DbParameter parameter)
        {
            _parameters.Insert(index, parameter);
        }
        else
        {
            throw new ArgumentException("Value must be of type DbParameter", nameof(value));
        }
    }

    public override bool IsFixedSize => false;

    public override bool IsReadOnly => false;

    public override bool IsSynchronized => false;

    public override void Remove(object? value)
    {
        if (value is DbParameter parameter)
        {
            _parameters.Remove(parameter);
        }
    }

    public override void RemoveAt(int index)
    {
        _parameters.RemoveAt(index);
    }
    public override void RemoveAt(string parameterName)
    {
        var index = IndexOf(parameterName);
        if (index >= 0)
        {
            _parameters.RemoveAt(index);
        }
    }
    protected override void SetParameter(int index, DbParameter value)
    {
        _parameters[index] = value;
    }
    protected override void SetParameter(string parameterName, DbParameter value)
    {
        var index = IndexOf(parameterName);
        if (index >= 0)
        {
            _parameters[index] = value;
        }
        else
        {
            throw new IndexOutOfRangeException($"Parameter with name '{parameterName}' not found.");
        }
    }
    public override object SyncRoot => ((ICollection)_parameters).SyncRoot;
}