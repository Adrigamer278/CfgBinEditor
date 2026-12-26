using Logic.Business.CfgBinEditorManagement.Contract;
using Logic.Business.CfgBinEditorManagement.Contract.DataClasses;
using Logic.Business.CfgBinEditorManagement.InternalContract;
using Logic.Domain.Level5Management.Contract.DataClasses;

namespace Logic.Business.CfgBinEditorManagement;

internal class EntryNamesProvider : IEntryNamesProvider
{
    private readonly IGameSettingsReader<EntryNameEntry> _reader;

    private readonly Dictionary<string, IDictionary<string, IDictionary<long, string>>> _names;
    private Exception? _readError;

    public EntryNamesProvider(IGameSettingsReader<EntryNameEntry> reader)
    {
        _reader = reader;

        _names = TryReadNames();
    }

    public bool TryGetError(out Exception? error)
    {
        error = _readError;
        return _readError != null;
    }

    public bool TryGetName(string game, T2bEntry entry, ValueLength length, out string? name)
    {
        name = null;

        if (entry.Values.Length <= 0)
            return false;

        if (entry.Values[0].Value is null)
            return false;

        return TryGetName(game, entry.Values[0].Value!, length, out name);
    }

    public bool TryGetName(string game, object entryValue, ValueLength length, out string? name)
    {
        name = null;

        if (!_names.TryGetValue(game, out IDictionary<string, IDictionary<long, string>>? gameNames))
            return false;

        long id;
        switch (length)
        {
            case ValueLength.Int when entryValue is int intValue:
                id = (uint)intValue;
                break;

            case ValueLength.Long when entryValue is long longValue:
                id = longValue;
                break;

            default:
                return false;
        }

        foreach (string key in gameNames.Keys)
        {
            if (gameNames[key].TryGetValue(id, out name))
                return true;
        }

        return false;
    }

    private Dictionary<string, IDictionary<string, IDictionary<long, string>>> TryReadNames()
    {
        try
        {
            var names = new Dictionary<string, IDictionary<string, IDictionary<long, string>>>();

            IDictionary<string, IDictionary<string, IList<EntryNameEntry>>> result = _reader.Read();
            foreach (string game in result.Keys)
            {
                names[game] = new Dictionary<string, IDictionary<long, string>>();
                foreach (string sectionName in result[game].Keys)
                {
                    names[game][sectionName] = result[game][sectionName].ToDictionary(x => x.Id, y => y.Name);
                }
            }

            return names;
        }
        catch (Exception e)
        {
            _readError = e;
        }

        return new Dictionary<string, IDictionary<string, IDictionary<long, string>>>();
    }
}