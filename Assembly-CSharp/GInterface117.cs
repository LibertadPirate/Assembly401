using System;
using System.Collections.Generic;
using GPUInstancer;
using UnityEngine;

// Token: 0x02000C5A RID: 3162
public interface GInterface117
{
	// Token: 0x060061BA RID: 25018
	Shader GetInstancedShader(List<ShaderInstance> shaderInstances, string shaderName);

	// Token: 0x060061BB RID: 25019
	Material GetInstancedMaterial(List<ShaderInstance> shaderInstances, Material originalMaterial);

	// Token: 0x060061BC RID: 25020
	bool ClearEmptyShaderInstances(List<ShaderInstance> shaderInstances);

	// Token: 0x060061BD RID: 25021
	bool IsShadersInstancedVersionExists(List<ShaderInstance> shaderInstances, string shaderName);

	// Token: 0x060061BE RID: 25022
	string GetExtensionCode();
}
