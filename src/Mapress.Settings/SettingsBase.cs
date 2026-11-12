using System;
using System.ComponentModel;
using System.Linq;
using System.Reflection;

namespace Mapress.Settings;

public abstract class SettingsBase
{
    public bool HasChanged()
    {
        foreach (var (field, defaultAttr) in Fields())
        {
            if (!Equals(field.GetValue(this), defaultAttr.Value))
            {
                return true;
            }
        }

        return false;
    }

    public void Reset()
    {
        foreach (var (field, defaultAttr) in Fields())
        {
            var convertedValue = Convert.ChangeType(defaultAttr.Value, field.FieldType);
            field.SetValue(this, convertedValue);
        }
    }

    public (FieldInfo, DefaultValueAttribute)[] Fields()
    {
        return [.. GetType()
            .GetFields(BindingFlags.Public | BindingFlags.Instance)
            .Select(x => (x, x.GetCustomAttribute<DefaultValueAttribute>()))
            .Where(x => x.Item2 is not null)!];
    }
}