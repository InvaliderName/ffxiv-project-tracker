using System.Buffers;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace ProjectTracker.Core;

// Only the definition crosses the boundary. Local history, projects and bindings never enter this API.
public static class PresetExchange
{
    private const string Marker = "ProjectTrackerPreset:";
    public const string Prefix = Marker + "1:";
    public const int MaxText = 2 * 1024 * 1024;
    public const int MaxJson = 4 * 1024 * 1024;
    private const int Digest = 32;
    private static readonly JsonSerializerOptions Wire = Options();

    private static JsonSerializerOptions Options()
    {
        var resolver = new DefaultJsonTypeInfoResolver();
        resolver.Modifiers.Add(type =>
        {
            if (type.Kind != JsonTypeInfoKind.Object) return;
            foreach (var prop in type.Properties.ToArray())
            {
                if (prop.Set == null || type.Type == typeof(Preset) && prop.Name is "Version" or "Created" or "Modified")
                    type.Properties.Remove(prop);
                else
                {
                    if (prop.Name == "Individual") prop.ShouldSerialize = (_,_) => true;
                    prop.IsRequired = true;
                }
            }
        });
        return new()
        {
            TypeInfoResolver=resolver, MaxDepth=16, AllowDuplicateProperties=false,
            RespectNullableAnnotations=true, UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow
        };
    }

    private static InvalidDataException Invalid() => new("Invalid preset data");
    private static InvalidDataException Limit() => new("Preset too large");

    public static string Export(Preset definition)
    {
        Validate(definition);
        var bytes=JsonSerializer.SerializeToUtf8Bytes(definition.Duplicate(definition.Name),Wire);
        if(bytes.Length>MaxJson)throw Limit();
        var packed=new byte[Digest+BrotliEncoder.GetMaxCompressedLength(bytes.Length)];
        if(!BrotliEncoder.TryCompress(bytes,packed.AsSpan(Digest),out int size,quality:5,window:20))
            throw Invalid();
        SHA256.HashData(packed.AsSpan(Digest,size),packed.AsSpan(0,Digest));
        string result=Prefix+Convert.ToBase64String(packed,0,Digest+size);
        if(result.Length>MaxText)throw Limit();
        return result;
    }

    public static Preset Decode(string text)
    {
        if(text is { Length: > MaxText })throw Limit();
        if(string.IsNullOrWhiteSpace(text))throw new InvalidDataException("Empty clipboard");
        text=text.Trim();
        if(!text.StartsWith(Marker,StringComparison.Ordinal))throw new InvalidDataException("Not a preset");
        if(!text.StartsWith(Prefix,StringComparison.Ordinal))throw new InvalidDataException("Unsupported exchange version");
        try
        {
            var packed=Convert.FromBase64String(text[Prefix.Length..]);
            if(packed.Length<=Digest || !text.AsSpan(Prefix.Length).SequenceEqual(Convert.ToBase64String(packed)))
                throw Invalid();
            var data=packed.AsSpan(Digest);
            if(!SHA256.HashData(data).AsSpan().SequenceEqual(packed.AsSpan(0,Digest)))throw Invalid();
            using var decoder=new BrotliDecoder();
            var json=new byte[MaxJson+1];
            var status=decoder.Decompress(data,json,out int used,out int size);
            if(status==OperationStatus.DestinationTooSmall || size>MaxJson)throw Limit();
            if(status!=OperationStatus.Done || used!=data.Length)throw Invalid();
            var d=JsonSerializer.Deserialize<Preset>(json.AsSpan(0,size),Wire) ?? throw Invalid();
            Validate(d);
            return d;
        }
        catch(Exception ex) when(ex is JsonException or FormatException or ArgumentException or OverflowException)
        {
            throw new InvalidDataException("Invalid preset data",ex);
        }
    }

    private static void Validate(Preset d)
    {
        // Bound work before the full domain validator. Collection element nullability is not enforced by JSON.
        if(d.Instances.Count>512 || d.Phases.Count>2048 || d.Roles.Count>512)throw Limit();
        if(d.Group!=null || d.Link!=null || d.Roles.Any(r=>r==null || r.Group!=null || r.Link!=null) ||
           d.Instances.Any(i=>i==null || i.Link!=null))throw Invalid();
        int remaining=20000;
        foreach(var p in d.Phases)
        {
            if(p==null)throw Invalid();
            if(p.Materials.Count>2048 || p.Steps.Count>2048 || p.Goals.Count>2048)throw Limit();
            if((remaining-=p.Steps.Count+p.Goals.Count+p.Materials.Count)<0)throw Limit();
            if(p.Steps.Any(s=>s==null))throw Invalid();
            foreach(var m in p.Materials.Concat(p.Steps.SelectMany(step=>step.Materials)))
                if(m==null || m.Notes?.Contains('\0')==true || m.Acquisition?.Contains('\0')==true)throw Invalid();
            foreach(var step in p.Steps)
                if(step.Materials.Count>2048 || (remaining-=step.Materials.Count)<0)throw Limit();
            var links=new HashSet<(Guid?,Guid)>();
            foreach(var g in p.Goals)
            {
                if(g==null || g.Group!=null || g.Link is Guid link && !links.Add((g.Step,link)))throw Invalid();
                if(!Enum.IsDefined(g.Target.Kind))throw new InvalidDataException("Unsupported requirement");
            }
        }
        var nodes=new Structure(d).Nodes.Concat(d.Phases.SelectMany(p=>p.Goals)).Concat(d.Roles).Append(d).ToArray();
        var ids=nodes.Select(n=>n.Id).ToHashSet();
        var mappings=new Dictionary<Guid,(Type Kind,bool IsGroup)>();
        foreach(var node in nodes)
        {
            if(node.Name.Length>1024 || node.Description.Length>32768)throw Limit();
            if(node.Name.Contains('\0') || node.Description.Contains('\0'))throw Invalid();
            void Verify(Guid? value,bool group)
            {
                if(value is not Guid key)return;
                var kind=(node.GetType(),group);
                if(key==Guid.Empty || ids.Contains(key) || mappings.TryGetValue(key,out var existing) && existing!=kind)
                    throw Invalid();
                mappings[key]=kind;
            }
            Verify(node.Group,true);
            Verify(node.Link,false);
        }
        if(Validation.Errors(d).Count!=0)throw Invalid();
    }
}
