using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class DOHBridgeChecks {
    [MenuItem("Dynasty of Heroes/Mobile Test/Check Bridge Costumes")]
    public static void Run() {
        foreach(var id in new[]{"MinSithu","NgaTint","NgaPyaeWa","Guard"}) {
            string asset="Bridge/"+id;
            var instance=UnityEngine.Object.Instantiate(Resources.Load<GameObject>(asset));
            var sampled=new Mesh();
            try {
                var skin=instance.GetComponentInChildren<SkinnedMeshRenderer>(true);
                var clip=Resources.LoadAll<AnimationClip>(asset).First(c=>c.legacy && c.length>3f && !c.name.StartsWith("__preview"));
                if(skin.sharedMesh.vertexCount<2000 || skin.bones.Length<12 ||
                   Resources.Load<Texture2D>(asset+"Cloth")==null)
                    throw new InvalidOperationException(id+" is missing its painted skin or skeleton.");
                var parts=instance.GetComponentsInChildren<Transform>(true);
                foreach(string marker in new[]{"FootOrigin","PaintUp","PaintRight","PaintFront"})
                    if(!parts.Any(t=>t.name==marker))throw new InvalidOperationException(id+" lacks "+marker);
                clip.SampleAnimation(instance,1.25f);skin.BakeMesh(sampled);
                var left=sampled.vertices;
                clip.SampleAnimation(instance,1.75f);skin.BakeMesh(sampled);
                if(!left.Zip(sampled.vertices,(a,b)=>Vector3.Distance(a,b)).Any(d=>d>sampled.bounds.size.y*.02f))
                    throw new InvalidOperationException(id+" has no visible deformation across the walk cycle.");
            } finally {
                UnityEngine.Object.DestroyImmediate(sampled);
                UnityEngine.Object.DestroyImmediate(instance);
            }
        }
        Debug.Log("Verified painted skins, walk deformation and projection markers for all four bridge models.");
    }
}
