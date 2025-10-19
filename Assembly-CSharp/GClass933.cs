using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x020007AC RID: 1964
public class GClass933 : GInterface40
{
	// Token: 0x06004183 RID: 16771 RVA: 0x003703F0 File Offset: 0x0036E5F0
	public void Replace(GameObject model)
	{
		this.List_0.Clear();
		foreach (Renderer renderer in model.GetComponentsInChildren<Renderer>().Where(new Func<Renderer, bool>(GClass933.Class574.class574_0.method_0)))
		{
			for (int i = 0; i < renderer.sharedMaterials.Length; i++)
			{
				if (!(renderer.sharedMaterials[i] == null) && !(renderer.sharedMaterials[i].shader.name == "Diffuse") && !(renderer.sharedMaterials[i].shader.name == "Standard") && !renderer.sharedMaterials[i].shader.name.Contains("_Icon"))
				{
					Material material = renderer.materials[i];
					this.List_0.Add(new GClass933.Struct133
					{
						Renderer = renderer,
						MaterialIndex = i,
						OriginalShader = material.shader
					});
					Shader shader = GClass872.Find(material.shader.name + "_Icon");
					material.shader = ((shader != null) ? shader : GClass872.Find("p0/Reflective/Bumped Specular SMap_Icon"));
				}
			}
		}
	}

	// Token: 0x06004184 RID: 16772 RVA: 0x0037057C File Offset: 0x0036E77C
	public void Restore()
	{
		foreach (GClass933.Struct133 @struct in this.List_0)
		{
			@struct.Renderer.materials[@struct.MaterialIndex].shader = @struct.OriginalShader;
		}
	}

	// Token: 0x0400350D RID: 13581
	[NonSerialized]
	public List<GClass933.Struct133> List_0 = new List<GClass933.Struct133>();

	// Token: 0x020024ED RID: 9453
	public struct Struct133
	{
		// Token: 0x0400DA48 RID: 55880
		public Renderer Renderer;

		// Token: 0x0400DA49 RID: 55881
		public int MaterialIndex;

		// Token: 0x0400DA4A RID: 55882
		public Shader OriginalShader;
	}

	// Token: 0x020024EE RID: 9454
	[CompilerGenerated]
	[Serializable]
	public class Class574
	{
		// Token: 0x060115C9 RID: 71113 RVA: 0x002346D9 File Offset: 0x002328D9
		public bool method_0(Renderer renderer)
		{
			return renderer.enabled;
		}

		// Token: 0x0400DA4B RID: 55883
		public static readonly GClass933.Class574 class574_0 = new GClass933.Class574();

		// Token: 0x0400DA4C RID: 55884
		public static Func<Renderer, bool> func_0;
	}
}
