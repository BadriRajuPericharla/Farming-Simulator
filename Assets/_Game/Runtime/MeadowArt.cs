using System.Collections.Generic;
using UnityEngine;

// Prototype kit. Each exported mesh has its origin at ground level.
internal sealed class MeadowArt
{
    readonly Dictionary<string, MeshRenderer> parts = new();
    readonly Dictionary<string, Material> palette = new();
    readonly Shader shader;
    readonly Transform root;
    readonly float facing;

    public MeadowArt(Shader shader, Transform root)
    {
        this.shader = shader;
        this.root = root;
        var kit = Resources.Load<GameObject>("MeadowKit");
        foreach (var part in kit.GetComponentsInChildren<MeshRenderer>())
            parts.Add(part.name, part);
        // The toes extend forward. Account for FBX axis conversion.
        facing = parts["LegA"].GetComponent<MeshFilter>().sharedMesh.bounds.center.z < 0 ? 0 : 180;
    }

    public Material Paint(string hex)
    {
        if(hex.Contains('.'))hex = hex.Split('.')[0];
        if (palette.TryGetValue(hex, out var material)) return material;
        if (!ColorUtility.TryParseHtmlString("#" + hex, out var color))
            throw new System.ArgumentException("Missing palette colour " + hex);
        material = new Material(shader) { color = color, name = hex };
        material.SetFloat("_Smoothness", .14f);
        palette.Add(hex, material);
        return material;
    }

    public Transform Part(string key, Vector3 position, Transform parent = null, string roof = null)
    {
        var source = parts[key];
        var obj = new GameObject(key);
        obj.transform.SetParent(parent ? parent : root, false);
        obj.transform.localPosition = position;
        obj.transform.localRotation = Quaternion.Euler(0, facing, 0);
        obj.AddComponent<MeshFilter>().sharedMesh = source.GetComponent<MeshFilter>().sharedMesh;
        var colors = source.sharedMaterials;
        for (int i = 0; i < colors.Length; i++)
        {
            string hex = colors[i].name;
            colors[i] = Paint(roof != null && hex.StartsWith("DA593B") ? roof : hex);
        }
        obj.AddComponent<MeshRenderer>().sharedMaterials = colors;
        return obj.transform;
    }

    public Transform Shape(PrimitiveType type, string color, Vector3 position, Vector3 size)
    {
        var obj = GameObject.CreatePrimitive(type);
        obj.GetComponent<Collider>().enabled = false;
        obj.transform.SetParent(root, false);
        obj.transform.position = position;
        obj.transform.localScale = size;
        obj.GetComponent<Renderer>().sharedMaterial = Paint(color);
        return obj.transform;
    }

    public void Dispose()
    {
        foreach (var mat in palette.Values) Object.Destroy(mat);
    }
}
