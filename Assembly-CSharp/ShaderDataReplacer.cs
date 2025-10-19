using System;
using UnityEngine;

// Token: 0x02000779 RID: 1913
public class ShaderDataReplacer : MonoBehaviour
{
	// Token: 0x040033F3 RID: 13299
	[SerializeField]
	public string _shaderNameToReplaceData = "p0/Reflective/Bumped Specular SMap";

	// Token: 0x040033F4 RID: 13300
	[SerializeField]
	public Cubemap _cubemap;

	// Token: 0x040033F5 RID: 13301
	[SerializeField]
	public Color _reflectColor = new Color(1f, 1f, 1f, 0.5f);

	// Token: 0x040033F6 RID: 13302
	[SerializeField]
	[Range(0.01f, 10f)]
	public float _specularness = 0.078125f;

	// Token: 0x040033F7 RID: 13303
	[SerializeField]
	[Range(0.01f, 10f)]
	public float _glossness = 1f;
}
