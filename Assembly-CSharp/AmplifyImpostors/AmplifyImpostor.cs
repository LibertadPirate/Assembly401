using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace AmplifyImpostors
{
	// Token: 0x020021CC RID: 8652
	public class AmplifyImpostor : MonoBehaviour
	{
		// Token: 0x17002C92 RID: 11410
		// (get) Token: 0x06010C70 RID: 68720 RVA: 0x0022E739 File Offset: 0x0022C939
		// (set) Token: 0x06010C71 RID: 68721 RVA: 0x0022E741 File Offset: 0x0022C941
		public AmplifyImpostorAsset Data
		{
			get
			{
				return this.m_data;
			}
			set
			{
				this.m_data = value;
			}
		}

		// Token: 0x17002C93 RID: 11411
		// (get) Token: 0x06010C72 RID: 68722 RVA: 0x0022E74A File Offset: 0x0022C94A
		// (set) Token: 0x06010C73 RID: 68723 RVA: 0x0022E752 File Offset: 0x0022C952
		public Transform RootTransform
		{
			get
			{
				return this.m_rootTransform;
			}
			set
			{
				this.m_rootTransform = value;
			}
		}

		// Token: 0x17002C94 RID: 11412
		// (get) Token: 0x06010C74 RID: 68724 RVA: 0x0022E75B File Offset: 0x0022C95B
		// (set) Token: 0x06010C75 RID: 68725 RVA: 0x0022E763 File Offset: 0x0022C963
		public LODGroup LodGroup
		{
			get
			{
				return this.m_lodGroup;
			}
			set
			{
				this.m_lodGroup = value;
			}
		}

		// Token: 0x17002C95 RID: 11413
		// (get) Token: 0x06010C76 RID: 68726 RVA: 0x0022E76C File Offset: 0x0022C96C
		// (set) Token: 0x06010C77 RID: 68727 RVA: 0x0022E774 File Offset: 0x0022C974
		public Renderer[] Renderers
		{
			get
			{
				return this.m_renderers;
			}
			set
			{
				this.m_renderers = value;
			}
		}

		// Token: 0x06010C78 RID: 68728 RVA: 0x0063E580 File Offset: 0x0063C780
		public void method_0(List<TextureOutput> outputList, bool standardRendering)
		{
			this.renderTexture_0 = new RenderTexture[outputList.Count];
			if (standardRendering && this.m_renderPipelineInUse == RenderPipelineInUse.HD)
			{
				this.renderTexture_0[0] = new RenderTexture((int)this.m_data.TexSize.x, (int)this.m_data.TexSize.y, 16, GraphicsFormat.R8G8B8A8_SRGB);
				this.renderTexture_0[0].Create();
				this.renderTexture_0[1] = new RenderTexture((int)this.m_data.TexSize.x, (int)this.m_data.TexSize.y, 16, GraphicsFormat.R8G8B8A8_UNorm);
				this.renderTexture_0[1].Create();
				this.renderTexture_0[2] = new RenderTexture((int)this.m_data.TexSize.x, (int)this.m_data.TexSize.y, 16, GraphicsFormat.R8G8B8A8_UNorm);
				this.renderTexture_0[2].Create();
				this.renderTexture_0[3] = new RenderTexture((int)this.m_data.TexSize.x, (int)this.m_data.TexSize.y, 16, GraphicsFormat.R16G16B16A16_SFloat);
				this.renderTexture_0[3].Create();
				this.renderTexture_0[4] = new RenderTexture((int)this.m_data.TexSize.x, (int)this.m_data.TexSize.y, 16, GraphicsFormat.R8G8B8A8_UNorm);
				this.renderTexture_0[4].Create();
			}
			else
			{
				for (int i = 0; i < this.renderTexture_0.Length; i++)
				{
					this.renderTexture_0[i] = new RenderTexture((int)this.m_data.TexSize.x, (int)this.m_data.TexSize.y, 16, outputList[i].SRGB ? RenderTextureFormat.ARGB32 : RenderTextureFormat.ARGBHalf);
					this.renderTexture_0[i].Create();
				}
			}
			this.renderTexture_2 = new RenderTexture((int)this.m_data.TexSize.x, (int)this.m_data.TexSize.y, 16, RenderTextureFormat.Depth);
			this.renderTexture_2.Create();
		}

		// Token: 0x06010C79 RID: 68729 RVA: 0x0063E794 File Offset: 0x0063C994
		public void method_1(List<TextureOutput> outputList)
		{
			this.renderTexture_1 = new RenderTexture[outputList.Count];
			for (int i = 0; i < this.renderTexture_1.Length; i++)
			{
				this.renderTexture_1[i] = new RenderTexture(256, 256, 16, outputList[i].SRGB ? RenderTextureFormat.ARGB32 : RenderTextureFormat.ARGBHalf);
				this.renderTexture_1[i].Create();
			}
			this.renderTexture_2 = new RenderTexture(256, 256, 16, RenderTextureFormat.Depth);
			this.renderTexture_2.Create();
		}

		// Token: 0x06010C7A RID: 68730 RVA: 0x0063E824 File Offset: 0x0063CA24
		public void method_2()
		{
			RenderTexture.active = null;
			RenderTexture[] array = this.renderTexture_0;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Release();
			}
			this.renderTexture_0 = null;
		}

		// Token: 0x06010C7B RID: 68731 RVA: 0x0063E85C File Offset: 0x0063CA5C
		public void method_3()
		{
			RenderTexture.active = null;
			RenderTexture[] array = this.renderTexture_1;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Release();
			}
			this.renderTexture_1 = null;
		}

		// Token: 0x06010C7C RID: 68732 RVA: 0x0063E894 File Offset: 0x0063CA94
		public void RenderImpostor(ImpostorType impostorType, int targetAmount, bool impostorMaps = true, bool combinedAlphas = false, bool useMinResolution = false, Shader customShader = null)
		{
			if (!impostorMaps && !combinedAlphas)
			{
				return;
			}
			if (targetAmount <= 0)
			{
				return;
			}
			bool flag = customShader == null;
			Dictionary<Material, Material> dictionary = new Dictionary<Material, Material>();
			CommandBuffer commandBuffer = new CommandBuffer();
			if (impostorMaps)
			{
				commandBuffer.name = "GBufferCatcher";
				RenderTargetIdentifier[] array = new RenderTargetIdentifier[targetAmount];
				for (int i = 0; i < targetAmount; i++)
				{
					array[i] = this.renderTexture_0[i];
				}
				commandBuffer.SetRenderTarget(array, this.renderTexture_2);
				commandBuffer.ClearRenderTarget(true, true, Color.clear, 1f);
			}
			CommandBuffer commandBuffer2 = new CommandBuffer();
			if (combinedAlphas)
			{
				commandBuffer2.name = "DepthAlphaCatcher";
				RenderTargetIdentifier[] array2 = new RenderTargetIdentifier[targetAmount];
				for (int j = 0; j < targetAmount; j++)
				{
					array2[j] = this.renderTexture_1[j];
				}
				commandBuffer2.SetRenderTarget(array2, this.renderTexture_2);
				commandBuffer2.ClearRenderTarget(true, true, Color.clear, 1f);
			}
			int horizontalFrames = this.m_data.HorizontalFrames;
			int num = this.m_data.HorizontalFrames;
			if (impostorType == ImpostorType.Spherical)
			{
				num = this.m_data.HorizontalFrames - 1;
				if (this.m_data.DecoupleAxisFrames)
				{
					num = this.m_data.VerticalFrames - 1;
				}
			}
			List<MeshFilter> list = new List<MeshFilter>();
			int k = 0;
			while (k < this.Renderers.Length)
			{
				if (this.Renderers[k] == null || !this.Renderers[k].enabled)
				{
					goto IL_1B6;
				}
				if (this.Renderers[k].shadowCastingMode == ShadowCastingMode.ShadowsOnly)
				{
					goto IL_1B6;
				}
				MeshFilter component = this.Renderers[k].GetComponent<MeshFilter>();
				if (!(component == null) && !(component.sharedMesh == null))
				{
					list.Add(component);
				}
				else
				{
					list.Add(null);
				}
				IL_1BE:
				k++;
				continue;
				IL_1B6:
				list.Add(null);
				goto IL_1BE;
			}
			int count = list.Count;
			for (int l = 0; l < horizontalFrames; l++)
			{
				for (int m = 0; m <= num; m++)
				{
					Bounds bounds = default(Bounds);
					Matrix4x4 matrix = this.method_4(impostorType, horizontalFrames, num, l, m);
					for (int n = 0; n < count; n++)
					{
						if (!(list[n] == null))
						{
							if (bounds.size == Vector3.zero)
							{
								bounds = list[n].sharedMesh.bounds.Transform(this.m_rootTransform.worldToLocalMatrix * this.Renderers[n].localToWorldMatrix);
							}
							else
							{
								bounds.Encapsulate(list[n].sharedMesh.bounds.Transform(this.m_rootTransform.worldToLocalMatrix * this.Renderers[n].localToWorldMatrix));
							}
						}
					}
					if (l == 0 && m == 0)
					{
						this.bounds_0 = bounds;
					}
					bounds = bounds.Transform(matrix);
					Matrix4x4 matrix4x = matrix.inverse * Matrix4x4.LookAt(bounds.center - new Vector3(0f, 0f, this.float_3 * 0.5f), bounds.center, Vector3.up);
					float num2 = this.float_2 * 0.5f;
					Matrix4x4 matrix4x2 = Matrix4x4.Ortho(-num2 + this.vector2_0.x, num2 + this.vector2_0.x, -num2 + this.vector2_0.y, num2 + this.vector2_0.y, 0f, -this.float_3);
					matrix4x = matrix4x.inverse * this.m_rootTransform.worldToLocalMatrix;
					if (flag && this.m_renderPipelineInUse == RenderPipelineInUse.HD)
					{
						matrix4x2 = GL.GetGPUProjectionMatrix(matrix4x2, true);
					}
					if (impostorMaps)
					{
						commandBuffer.SetViewProjectionMatrices(matrix4x, matrix4x2);
						commandBuffer.SetViewport(new Rect(this.m_data.TexSize.x / (float)horizontalFrames * (float)l, this.m_data.TexSize.y / (float)(num + ((impostorType == ImpostorType.Spherical) ? 1 : 0)) * (float)m, this.m_data.TexSize.x / (float)this.m_data.HorizontalFrames, this.m_data.TexSize.y / (float)this.m_data.VerticalFrames));
						if (flag && this.m_renderPipelineInUse == RenderPipelineInUse.HD)
						{
							GClass4075.SetupShaderVariableGlobals(matrix4x, matrix4x2, commandBuffer);
							commandBuffer.SetGlobalMatrix("_ViewMatrix", matrix4x);
							commandBuffer.SetGlobalMatrix("_InvViewMatrix", matrix4x.inverse);
							commandBuffer.SetGlobalMatrix("_ProjMatrix", matrix4x2);
							commandBuffer.SetGlobalMatrix("_ViewProjMatrix", matrix4x2 * matrix4x);
							commandBuffer.SetGlobalVector("_WorldSpaceCameraPos", Vector4.zero);
						}
					}
					if (combinedAlphas)
					{
						commandBuffer2.SetViewProjectionMatrices(matrix4x, matrix4x2);
						commandBuffer2.SetViewport(new Rect(0f, 0f, 256f, 256f));
						if (flag && this.m_renderPipelineInUse == RenderPipelineInUse.HD)
						{
							GClass4075.SetupShaderVariableGlobals(matrix4x, matrix4x2, commandBuffer2);
							commandBuffer2.SetGlobalMatrix("_ViewMatrix", matrix4x);
							commandBuffer2.SetGlobalMatrix("_InvViewMatrix", matrix4x.inverse);
							commandBuffer2.SetGlobalMatrix("_ProjMatrix", matrix4x2);
							commandBuffer2.SetGlobalMatrix("_ViewProjMatrix", matrix4x2 * matrix4x);
							commandBuffer2.SetGlobalVector("_WorldSpaceCameraPos", Vector4.zero);
						}
					}
					for (int num3 = 0; num3 < count; num3++)
					{
						if (!(list[num3] == null))
						{
							Material[] sharedMaterials = this.Renderers[num3].sharedMaterials;
							for (int num4 = 0; num4 < sharedMaterials.Length; num4++)
							{
								Material material = null;
								Mesh sharedMesh = list[num3].sharedMesh;
								int num5 = 0;
								int num6;
								if (flag)
								{
									material = sharedMaterials[num4];
									num5 = material.FindPass("DEFERRED");
									if (num5 == -1)
									{
										num5 = material.FindPass("Deferred");
									}
									if (num5 == -1)
									{
										num5 = material.FindPass("GBuffer");
									}
									num6 = material.FindPass("DepthOnly");
									if (num5 == -1)
									{
										num5 = 0;
										for (int num7 = 0; num7 < material.passCount; num7++)
										{
											if (material.GetTag("LightMode", true).Equals("Deferred"))
											{
												num5 = num7;
												break;
											}
										}
									}
									commandBuffer.EnableShaderKeyword("UNITY_HDR_ON");
								}
								else
								{
									num6 = -1;
									if (!dictionary.TryGetValue(sharedMaterials[num4], out material))
									{
										material = new Material(customShader)
										{
											hideFlags = HideFlags.HideAndDontSave
										};
										dictionary.Add(sharedMaterials[num4], material);
									}
								}
								bool flag2 = this.Renderers[num3].lightmapIndex > -1;
								bool flag3 = this.Renderers[num3].realtimeLightmapIndex > -1;
								if ((flag2 || flag3) && !flag)
								{
									commandBuffer.EnableShaderKeyword("LIGHTMAP_ON");
									if (flag2)
									{
										commandBuffer.SetGlobalVector("unity_LightmapST", this.Renderers[num3].lightmapScaleOffset);
									}
									if (flag3)
									{
										commandBuffer.EnableShaderKeyword("DYNAMICLIGHTMAP_ON");
										commandBuffer.SetGlobalVector("unity_DynamicLightmapST", this.Renderers[num3].realtimeLightmapScaleOffset);
									}
									else
									{
										commandBuffer.DisableShaderKeyword("DYNAMICLIGHTMAP_ON");
									}
									if (flag2 && flag3)
									{
										commandBuffer.EnableShaderKeyword("DIRLIGHTMAP_COMBINED");
									}
									else
									{
										commandBuffer.DisableShaderKeyword("DIRLIGHTMAP_COMBINED");
									}
								}
								else
								{
									commandBuffer.DisableShaderKeyword("LIGHTMAP_ON");
									commandBuffer.DisableShaderKeyword("DYNAMICLIGHTMAP_ON");
									commandBuffer.DisableShaderKeyword("DIRLIGHTMAP_COMBINED");
								}
								commandBuffer.DisableShaderKeyword("LIGHTPROBE_SH");
								if (impostorMaps)
								{
									if (num6 > -1)
									{
										commandBuffer.DrawRenderer(this.Renderers[num3], material, num4, num6);
									}
									commandBuffer.DrawRenderer(this.Renderers[num3], material, num4, num5);
								}
								if (combinedAlphas)
								{
									if (num6 > -1)
									{
										commandBuffer2.DrawRenderer(this.Renderers[num3], material, num4, num6);
									}
									commandBuffer2.DrawRenderer(this.Renderers[num3], material, num4, num5);
								}
							}
						}
					}
					if (impostorMaps)
					{
						Graphics.ExecuteCommandBuffer(commandBuffer);
					}
					if (combinedAlphas)
					{
						Graphics.ExecuteCommandBuffer(commandBuffer2);
					}
				}
			}
			list.Clear();
			foreach (KeyValuePair<Material, Material> keyValuePair in dictionary)
			{
				Material value = keyValuePair.Value;
				if (value != null)
				{
					if (!Application.isPlaying)
					{
						UnityEngine.Object.DestroyImmediate(value);
					}
				}
			}
			dictionary.Clear();
			commandBuffer.Release();
			commandBuffer = null;
			commandBuffer2.Release();
			commandBuffer2 = null;
		}

		// Token: 0x06010C7D RID: 68733 RVA: 0x0063F0F8 File Offset: 0x0063D2F8
		public Matrix4x4 method_4(ImpostorType impostorType, int hframes, int vframes, int x, int y)
		{
			Matrix4x4 result = Matrix4x4.identity;
			if (impostorType == ImpostorType.Spherical)
			{
				float num = 0f;
				if (vframes > 0)
				{
					num = -(180f / (float)vframes);
				}
				Quaternion lhs = Quaternion.Euler(num * (float)y + 90f, 0f, 0f);
				Quaternion rhs = Quaternion.Euler(0f, 360f / (float)hframes * (float)x + -90f, 0f);
				result = Matrix4x4.Rotate(lhs * rhs);
			}
			else if (impostorType == ImpostorType.Octahedron)
			{
				Vector3 vector = this.method_6((float)x / ((float)hframes - 1f) * 2f - 1f, (float)y / ((float)vframes - 1f) * 2f - 1f);
				result = Matrix4x4.Rotate(Quaternion.LookRotation(new Vector3(vector.x * -1f, vector.z * -1f, vector.y * -1f), Vector3.up)).inverse;
			}
			else if (impostorType == ImpostorType.HemiOctahedron)
			{
				Vector3 vector2 = this.method_7((float)x / ((float)hframes - 1f) * 2f - 1f, (float)y / ((float)vframes - 1f) * 2f - 1f);
				result = Matrix4x4.Rotate(Quaternion.LookRotation(new Vector3(vector2.x * -1f, vector2.z * -1f, vector2.y * -1f), Vector3.up)).inverse;
			}
			return result;
		}

		// Token: 0x06010C7E RID: 68734 RVA: 0x0063F274 File Offset: 0x0063D474
		public Vector3 method_5(Vector2 oct)
		{
			Vector3 vector = new Vector3(oct.x, oct.y, 1f - Mathf.Abs(oct.x) - Mathf.Abs(oct.y));
			float num = Mathf.Clamp01(-vector.z);
			vector.Set(vector.x + ((vector.x >= 0f) ? (-num) : num), vector.y + ((vector.y >= 0f) ? (-num) : num), vector.z);
			vector = Vector3.Normalize(vector);
			return vector;
		}

		// Token: 0x06010C7F RID: 68735 RVA: 0x0063F308 File Offset: 0x0063D508
		public Vector3 method_6(float x, float y)
		{
			Vector3 vector = new Vector3(x, y, 1f - Mathf.Abs(x) - Mathf.Abs(y));
			float num = Mathf.Clamp01(-vector.z);
			vector.Set(vector.x + ((vector.x >= 0f) ? (-num) : num), vector.y + ((vector.y >= 0f) ? (-num) : num), vector.z);
			vector = Vector3.Normalize(vector);
			return vector;
		}

		// Token: 0x06010C80 RID: 68736 RVA: 0x0063F388 File Offset: 0x0063D588
		public Vector3 method_7(float x, float y)
		{
			float num = x;
			float num2 = y;
			x = (num + num2) * 0.5f;
			y = (num - num2) * 0.5f;
			return Vector3.Normalize(new Vector3(x, y, 1f - Mathf.Abs(x) - Mathf.Abs(y)));
		}

		// Token: 0x06010C81 RID: 68737 RVA: 0x0063F3D0 File Offset: 0x0063D5D0
		public void GenerateAutomaticMesh(AmplifyImpostorAsset data)
		{
			Rect rect = new Rect(0f, 0f, (float)this.m_alphaTex.width, (float)this.m_alphaTex.height);
			Vector2[][] array;
			GClass4078.GenerateOutline(this.m_alphaTex, rect, data.Tolerance, 254, false, out array);
			int num = 0;
			for (int i = 0; i < array.Length; i++)
			{
				num += array[i].Length;
			}
			data.ShapePoints = new Vector2[num];
			int num2 = 0;
			for (int j = 0; j < array.Length; j++)
			{
				for (int k = 0; k < array[j].Length; k++)
				{
					data.ShapePoints[num2] = array[j][k] + new Vector2((float)this.m_alphaTex.width * 0.5f, (float)this.m_alphaTex.height * 0.5f);
					data.ShapePoints[num2] = Vector2.Scale(data.ShapePoints[num2], new Vector2(1f / (float)this.m_alphaTex.width, 1f / (float)this.m_alphaTex.height));
					num2++;
				}
			}
			data.ShapePoints = GClass4080.ConvexHull(data.ShapePoints);
			data.ShapePoints = GClass4080.ReduceVertices(data.ShapePoints, data.MaxVertices);
			data.ShapePoints = GClass4080.ScaleAlongNormals(data.ShapePoints, data.NormalScale);
			for (int l = 0; l < data.ShapePoints.Length; l++)
			{
				data.ShapePoints[l].x = Mathf.Clamp01(data.ShapePoints[l].x);
				data.ShapePoints[l].y = Mathf.Clamp01(data.ShapePoints[l].y);
			}
			data.ShapePoints = GClass4080.ConvexHull(data.ShapePoints);
			for (int m = 0; m < data.ShapePoints.Length; m++)
			{
				data.ShapePoints[m] = new Vector2(data.ShapePoints[m].x, 1f - data.ShapePoints[m].y);
			}
		}

		// Token: 0x06010C82 RID: 68738 RVA: 0x0063F61C File Offset: 0x0063D81C
		public Mesh GenerateMesh(Vector2[] points, Vector3 offset, float width = 1f, float height = 1f, bool invertY = true)
		{
			Vector2[] array = new Vector2[points.Length];
			Vector2[] array2 = new Vector2[points.Length];
			Array.Copy(points, array, points.Length);
			float num = width * 0.5f;
			float num2 = height * 0.5f;
			if (invertY)
			{
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = new Vector2(array[i].x, 1f - array[i].y);
				}
			}
			Array.Copy(array, array2, array.Length);
			for (int j = 0; j < array.Length; j++)
			{
				array[j] = new Vector2(array[j].x * width - num + this.vector2_0.x, array[j].y * height - num2 + this.vector2_0.y);
			}
			GClass4082 gclass = new GClass4082(array);
			int[] triangles = gclass.Triangulate();
			Vector3[] array3 = new Vector3[gclass.Points.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = new Vector3(gclass.Points[k].x, gclass.Points[k].y, 0f);
			}
			Mesh mesh = new Mesh();
			mesh.vertices = array3;
			mesh.uv = array2;
			mesh.triangles = triangles;
			mesh.RecalculateNormals();
			mesh.bounds = new Bounds(offset, this.bounds_0.size);
			return mesh;
		}

		// Token: 0x06010C83 RID: 68739 RVA: 0x0063F7A8 File Offset: 0x0063D9A8
		public static bool? smethod_0(AmplifyImpostor impostor, AmplifyImpostor reference)
		{
			if (reference == null || impostor == null)
			{
				return null;
			}
			if (impostor == reference)
			{
				return new bool?(true);
			}
			return new bool?(Math.Abs(impostor.float_2 - reference.float_2) < 1E-06f && Math.Abs(impostor.float_3 - reference.float_3) < 1E-06f && impostor.m_data.HorizontalFrames == reference.m_data.HorizontalFrames && impostor.m_data.VerticalFrames == reference.m_data.VerticalFrames);
		}

		// Token: 0x06010C84 RID: 68740 RVA: 0x0063F848 File Offset: 0x0063DA48
		public void method_8(Material material)
		{
			Vector4 vector = new Vector4(this.bounds_0.center.x, this.bounds_0.center.y, this.bounds_0.center.z, 1f);
			Vector4 offset = new Vector4(vector.x, vector.y, vector.z, -this.vector2_0.y / this.float_2);
			Vector4 sizeOffset = new Vector4(this.float_2, this.float_3, this.vector2_0.x / this.float_2 / (float)this.m_data.HorizontalFrames, this.vector2_0.y / this.float_2 / (float)this.m_data.VerticalFrames);
			this.method_9(material, offset, sizeOffset);
		}

		// Token: 0x06010C85 RID: 68741 RVA: 0x0063F918 File Offset: 0x0063DB18
		public void method_9(Material material, Vector4 offset, Vector4 sizeOffset)
		{
			material.SetFloat(AmplifyImpostor.Property_Frames, (float)this.m_data.HorizontalFrames);
			material.SetFloat(AmplifyImpostor.Property_ImpostorSize, this.float_2);
			material.SetVector(AmplifyImpostor.Property_Offset, offset);
			material.SetFloat(AmplifyImpostor.Property_DepthSize, this.float_3);
			material.SetFloat(AmplifyImpostor.Property_FramesX, (float)this.m_data.HorizontalFrames);
			material.SetFloat(AmplifyImpostor.Property_FramesY, (float)this.m_data.VerticalFrames);
			material.SetFloat(AmplifyImpostor.Property_AI_Frames, (float)this.m_data.HorizontalFrames);
			material.SetFloat(AmplifyImpostor.Property_AI_ImpostorSize, this.float_2);
			material.SetVector(AmplifyImpostor.Property_AI_Offset, offset);
			material.SetVector(AmplifyImpostor.Property_AI_SizeOffset, sizeOffset);
			material.SetFloat(AmplifyImpostor.Property_AI_DepthSize, this.float_3);
			material.SetFloat(AmplifyImpostor.Property_AI_FramesX, (float)this.m_data.HorizontalFrames);
			material.SetFloat(AmplifyImpostor.Property_AI_FramesY, (float)this.m_data.VerticalFrames);
		}

		// Token: 0x0400CDF3 RID: 52723
		private const string string_0 = "e82933f4c0eb9ba42aab0739f48efe21";

		// Token: 0x0400CDF4 RID: 52724
		private const string string_1 = "57c23892d43bc9f458360024c5985405";

		// Token: 0x0400CDF5 RID: 52725
		private const string string_2 = "31bd3cd74692f384a916d9d7ea87710d";

		// Token: 0x0400CDF6 RID: 52726
		private const string string_3 = "572f9be5706148142b8da6e9de53acdb";

		// Token: 0x0400CDF7 RID: 52727
		private const string string_4 = "e4786beb7716da54dbb02a632681cc37";

		// Token: 0x0400CDF8 RID: 52728
		private const string string_5 = "089f3a2f6b5f48348a48c755f8d9a7a2";

		// Token: 0x0400CDF9 RID: 52729
		private const string string_6 = "94e2ddcdfb3257a43872042f97e2fb01";

		// Token: 0x0400CDFA RID: 52730
		private const string string_7 = "990451a2073f6994ebf9fd6f90a842b3";

		// Token: 0x0400CDFB RID: 52731
		private const string string_8 = "47b6b3dcefe0eaf4997acf89caf8c75e";

		// Token: 0x0400CDFC RID: 52732
		private const string string_9 = "56236dc63ad9b7949b63a27f0ad180b3";

		// Token: 0x0400CDFD RID: 52733
		private const string string_10 = "175c951fec709c44fa2f26b8ab78b8dd";

		// Token: 0x0400CDFE RID: 52734
		private const string string_11 = "0403878495ffa3c4e9d4bcb3eac9b559";

		// Token: 0x0400CDFF RID: 52735
		private const string string_12 = "83dd8de9a5c14874884f9012def4fdcc";

		// Token: 0x0400CE00 RID: 52736
		private const string string_13 = "da79d698f4bf0164e910ad798d07efdf";

		// Token: 0x0400CE01 RID: 52737
		public static readonly int Property_HueVariation = Shader.PropertyToID("_HueVariation");

		// Token: 0x0400CE02 RID: 52738
		public static readonly int Property_Hue = Shader.PropertyToID("_Hue");

		// Token: 0x0400CE03 RID: 52739
		public static readonly int Property_Hemi = Shader.PropertyToID("_Hemi");

		// Token: 0x0400CE04 RID: 52740
		public const string KEYWORD_HEMI_ON = "_HEMI_ON";

		// Token: 0x0400CE05 RID: 52741
		public const string _WIND = "_WIND";

		// Token: 0x0400CE06 RID: 52742
		public static readonly int Property_AlbedoArray = Shader.PropertyToID("_AlbedoArray");

		// Token: 0x0400CE07 RID: 52743
		public static readonly int Property_NormalsArray = Shader.PropertyToID("_NormalsArray");

		// Token: 0x0400CE08 RID: 52744
		public static readonly int Property_Albedo = Shader.PropertyToID("_Albedo");

		// Token: 0x0400CE09 RID: 52745
		public static readonly int Property_Normals = Shader.PropertyToID("_Normals");

		// Token: 0x0400CE0A RID: 52746
		public static readonly int Property_Specular = Shader.PropertyToID("_Specular");

		// Token: 0x0400CE0B RID: 52747
		public static readonly int Property_Emission = Shader.PropertyToID("_Emission");

		// Token: 0x0400CE0C RID: 52748
		public static readonly int Property_Index = Shader.PropertyToID("_Index");

		// Token: 0x0400CE0D RID: 52749
		public static readonly int Property_Frames = Shader.PropertyToID("_Frames");

		// Token: 0x0400CE0E RID: 52750
		public static readonly int Property_ImpostorSize = Shader.PropertyToID("_ImpostorSize");

		// Token: 0x0400CE0F RID: 52751
		public static readonly int Property_Offset = Shader.PropertyToID("_Offset");

		// Token: 0x0400CE10 RID: 52752
		public static readonly int Property_DepthSize = Shader.PropertyToID("_DepthSize");

		// Token: 0x0400CE11 RID: 52753
		public static readonly int Property_ClipMask = Shader.PropertyToID("_ClipMask");

		// Token: 0x0400CE12 RID: 52754
		public static readonly int Property_AI_ShadowBias = Shader.PropertyToID("_AI_ShadowBias");

		// Token: 0x0400CE13 RID: 52755
		public static readonly int Property_AI_ShadowView = Shader.PropertyToID("_AI_ShadowView");

		// Token: 0x0400CE14 RID: 52756
		public static readonly int Property_FramesX = Shader.PropertyToID("_FramesX");

		// Token: 0x0400CE15 RID: 52757
		public static readonly int Property_FramesY = Shader.PropertyToID("_FramesY");

		// Token: 0x0400CE16 RID: 52758
		public static readonly int Property_AI_Frames = Shader.PropertyToID("_AI_Frames");

		// Token: 0x0400CE17 RID: 52759
		public static readonly int Property_AI_ImpostorSize = Shader.PropertyToID("_AI_ImpostorSize");

		// Token: 0x0400CE18 RID: 52760
		public static readonly int Property_AI_Offset = Shader.PropertyToID("_AI_Offset");

		// Token: 0x0400CE19 RID: 52761
		public static readonly int Property_AI_SizeOffset = Shader.PropertyToID("_AI_SizeOffset");

		// Token: 0x0400CE1A RID: 52762
		public static readonly int Property_TextureBias = Shader.PropertyToID("_TextureBias");

		// Token: 0x0400CE1B RID: 52763
		public static readonly int Property_Parallax = Shader.PropertyToID("_Parallax");

		// Token: 0x0400CE1C RID: 52764
		public static readonly int Property_AI_DepthSize = Shader.PropertyToID("_AI_DepthSize");

		// Token: 0x0400CE1D RID: 52765
		public static readonly int Property_AI_FramesX = Shader.PropertyToID("_AI_FramesX");

		// Token: 0x0400CE1E RID: 52766
		public static readonly int Property_AI_FramesY = Shader.PropertyToID("_AI_FramesY");

		// Token: 0x0400CE1F RID: 52767
		public static readonly int Property_AI_AlphaToCoverage = Shader.PropertyToID("_AI_AlphaToCoverage");

		// Token: 0x0400CE20 RID: 52768
		[SerializeField]
		private AmplifyImpostorAsset m_data;

		// Token: 0x0400CE21 RID: 52769
		[SerializeField]
		private Transform m_rootTransform;

		// Token: 0x0400CE22 RID: 52770
		[SerializeField]
		private LODGroup m_lodGroup;

		// Token: 0x0400CE23 RID: 52771
		[SerializeField]
		private Renderer[] m_renderers;

		// Token: 0x0400CE24 RID: 52772
		public LODReplacement m_lodReplacement = LODReplacement.ReplaceLast;

		// Token: 0x0400CE25 RID: 52773
		[SerializeField]
		public RenderPipelineInUse m_renderPipelineInUse;

		// Token: 0x0400CE26 RID: 52774
		public int m_insertIndex = 1;

		// Token: 0x0400CE27 RID: 52775
		[SerializeField]
		public GameObject m_lastImpostor;

		// Token: 0x0400CE28 RID: 52776
		[SerializeField]
		public string m_folderPath;

		// Token: 0x0400CE29 RID: 52777
		[NonSerialized]
		public string m_impostorName = string.Empty;

		// Token: 0x0400CE2A RID: 52778
		[SerializeField]
		public CutMode m_cutMode;

		// Token: 0x0400CE2B RID: 52779
		[NonSerialized]
		private const float float_0 = -90f;

		// Token: 0x0400CE2C RID: 52780
		[NonSerialized]
		private const float float_1 = 90f;

		// Token: 0x0400CE2D RID: 52781
		[NonSerialized]
		private const int int_0 = 256;

		// Token: 0x0400CE2E RID: 52782
		[NonSerialized]
		private RenderTexture[] renderTexture_0;

		// Token: 0x0400CE2F RID: 52783
		[NonSerialized]
		private RenderTexture[] renderTexture_1;

		// Token: 0x0400CE30 RID: 52784
		[NonSerialized]
		private RenderTexture renderTexture_2;

		// Token: 0x0400CE31 RID: 52785
		[NonSerialized]
		public Texture2D m_alphaTex;

		// Token: 0x0400CE32 RID: 52786
		[NonSerialized]
		private float float_2;

		// Token: 0x0400CE33 RID: 52787
		[NonSerialized]
		private float float_3;

		// Token: 0x0400CE34 RID: 52788
		[NonSerialized]
		private Vector2 vector2_0 = Vector2.zero;

		// Token: 0x0400CE35 RID: 52789
		[NonSerialized]
		private Bounds bounds_0;

		// Token: 0x0400CE36 RID: 52790
		[NonSerialized]
		private Vector3 vector3_0 = Vector3.zero;

		// Token: 0x0400CE37 RID: 52791
		[NonSerialized]
		private Quaternion quaternion_0 = Quaternion.identity;

		// Token: 0x0400CE38 RID: 52792
		[NonSerialized]
		private Vector3 vector3_1 = Vector3.one;

		// Token: 0x0400CE39 RID: 52793
		[NonSerialized]
		private const int int_1 = 65536;
	}
}
