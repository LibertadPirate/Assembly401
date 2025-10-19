using System;
using System.Collections.Generic;
using UnityEngine;

namespace MirzaBeig.Scripting.Effects
{
	// Token: 0x02000C8E RID: 3214
	[RequireComponent(typeof(ParticleSystem))]
	[AddComponentMenu("Effects/Particle Plexus")]
	public class ParticlePlexus : MonoBehaviour
	{
		// Token: 0x06006396 RID: 25494 RVA: 0x001BA607 File Offset: 0x001B8807
		public void Start()
		{
			this.particleSystem_0 = base.GetComponent<ParticleSystem>();
			this.mainModule_0 = this.particleSystem_0.main;
			this.transform_0 = base.transform;
		}

		// Token: 0x06006397 RID: 25495 RVA: 0x0041C6B0 File Offset: 0x0041A8B0
		public void OnDisable()
		{
			for (int i = 0; i < this.list_0.Count; i++)
			{
				this.list_0[i].enabled = false;
			}
		}

		// Token: 0x06006398 RID: 25496 RVA: 0x001BA632 File Offset: 0x001B8832
		public void OnBecameVisible()
		{
			this.bool_0 = true;
		}

		// Token: 0x06006399 RID: 25497 RVA: 0x001BA63B File Offset: 0x001B883B
		public void OnBecameInvisible()
		{
			this.bool_0 = false;
		}

		// Token: 0x0600639A RID: 25498 RVA: 0x0041C6E8 File Offset: 0x0041A8E8
		public void LateUpdate()
		{
			int num = this.list_0.Count;
			if (num > this.maxLineRenderers)
			{
				for (int i = this.maxLineRenderers; i < num; i++)
				{
					UnityEngine.Object.Destroy(this.list_0[i].gameObject);
				}
				this.list_0.RemoveRange(this.maxLineRenderers, num - this.maxLineRenderers);
				num -= num - this.maxLineRenderers;
			}
			if (this.alwaysUpdate || this.bool_0)
			{
				int maxParticles = this.mainModule_0.maxParticles;
				if (this.particle_0 == null || this.particle_0.Length < maxParticles)
				{
					this.particle_0 = new ParticleSystem.Particle[maxParticles];
					this.vector3_0 = new Vector3[maxParticles];
					this.color_0 = new Color[maxParticles];
					this.float_0 = new float[maxParticles];
				}
				this.float_1 += Time.deltaTime;
				if (this.float_1 >= this.delay)
				{
					this.float_1 = 0f;
					int num2 = 0;
					if (this.maxConnections > 0 && this.maxLineRenderers > 0)
					{
						this.particleSystem_0.GetParticles(this.particle_0);
						int particleCount = this.particleSystem_0.particleCount;
						float num3 = this.maxDistance * this.maxDistance;
						ParticleSystemSimulationSpace simulationSpace = this.mainModule_0.simulationSpace;
						ParticleSystemScalingMode scalingMode = this.mainModule_0.scalingMode;
						Transform customSimulationSpace = this.mainModule_0.customSimulationSpace;
						Color startColor = this.lineRendererTemplate.startColor;
						Color endColor = this.lineRendererTemplate.endColor;
						float a = this.lineRendererTemplate.startWidth * this.lineRendererTemplate.widthMultiplier;
						float a2 = this.lineRendererTemplate.endWidth * this.lineRendererTemplate.widthMultiplier;
						for (int j = 0; j < particleCount; j++)
						{
							this.vector3_0[j] = this.particle_0[j].position;
							this.color_0[j] = this.particle_0[j].GetCurrentColor(this.particleSystem_0);
							this.float_0[j] = this.particle_0[j].GetCurrentSize(this.particleSystem_0);
						}
						if (simulationSpace == ParticleSystemSimulationSpace.World)
						{
							for (int k = 0; k < particleCount; k++)
							{
								if (num2 == this.maxLineRenderers)
								{
									break;
								}
								Color color = this.color_0[k];
								Color startColor2 = Color.LerpUnclamped(startColor, color, this.colourFromParticle);
								startColor2.a = Mathf.LerpUnclamped(startColor.a, color.a, this.alphaFromParticle);
								float startWidth = Mathf.LerpUnclamped(a, this.float_0[k], this.widthFromParticle);
								int num4 = 0;
								for (int l = k + 1; l < particleCount; l++)
								{
									Vector3 vector;
									vector.x = this.vector3_0[k].x - this.vector3_0[l].x;
									vector.y = this.vector3_0[k].y - this.vector3_0[l].y;
									vector.z = this.vector3_0[k].z - this.vector3_0[l].z;
									if (vector.x * vector.x + vector.y * vector.y + vector.z * vector.z <= num3)
									{
										LineRenderer lineRenderer;
										if (num2 == num)
										{
											lineRenderer = UnityEngine.Object.Instantiate<LineRenderer>(this.lineRendererTemplate, this.transform_0, false);
											this.list_0.Add(lineRenderer);
											num++;
										}
										lineRenderer = this.list_0[num2];
										lineRenderer.enabled = true;
										lineRenderer.SetPosition(0, this.vector3_0[k]);
										lineRenderer.SetPosition(1, this.vector3_0[l]);
										lineRenderer.startColor = startColor2;
										color = this.color_0[l];
										Color endColor2 = Color.LerpUnclamped(endColor, color, this.colourFromParticle);
										endColor2.a = Mathf.LerpUnclamped(endColor.a, color.a, this.alphaFromParticle);
										lineRenderer.endColor = endColor2;
										lineRenderer.startWidth = startWidth;
										lineRenderer.endWidth = Mathf.LerpUnclamped(a2, this.float_0[l], this.widthFromParticle);
										num2++;
										num4++;
										if (num4 == this.maxConnections || num2 == this.maxLineRenderers)
										{
											break;
										}
									}
								}
							}
						}
						else
						{
							Vector3 vector2 = Vector3.zero;
							Quaternion rotation = Quaternion.identity;
							Vector3 vector3 = Vector3.one;
							Transform transform = this.transform_0;
							if (simulationSpace != ParticleSystemSimulationSpace.Local)
							{
								if (simulationSpace != ParticleSystemSimulationSpace.Custom)
								{
									throw new NotSupportedException(string.Format("Unsupported scaling mode '{0}'.", simulationSpace));
								}
								transform = customSimulationSpace;
								vector2 = transform.position;
								rotation = transform.rotation;
								vector3 = transform.localScale;
							}
							else
							{
								vector2 = transform.position;
								rotation = transform.rotation;
								vector3 = transform.localScale;
							}
							Vector3 vector4 = Vector3.zero;
							Vector3 vector5 = Vector3.zero;
							for (int m = 0; m < particleCount; m++)
							{
								if (num2 == this.maxLineRenderers)
								{
									break;
								}
								if (simulationSpace == ParticleSystemSimulationSpace.Local || simulationSpace == ParticleSystemSimulationSpace.Custom)
								{
									switch (scalingMode)
									{
									case ParticleSystemScalingMode.Hierarchy:
										vector4 = transform.TransformPoint(this.vector3_0[m]);
										break;
									case ParticleSystemScalingMode.Local:
										vector4.x = this.vector3_0[m].x * vector3.x;
										vector4.y = this.vector3_0[m].y * vector3.y;
										vector4.z = this.vector3_0[m].z * vector3.z;
										vector4 = rotation * vector4;
										vector4.x += vector2.x;
										vector4.y += vector2.y;
										vector4.z += vector2.z;
										break;
									case ParticleSystemScalingMode.Shape:
										vector4 = rotation * this.vector3_0[m];
										vector4.x += vector2.x;
										vector4.y += vector2.y;
										vector4.z += vector2.z;
										break;
									default:
										throw new NotSupportedException(string.Format("Unsupported scaling mode '{0}'.", scalingMode));
									}
								}
								Color color2 = this.color_0[m];
								Color startColor3 = Color.LerpUnclamped(startColor, color2, this.colourFromParticle);
								startColor3.a = Mathf.LerpUnclamped(startColor.a, color2.a, this.alphaFromParticle);
								float startWidth2 = Mathf.LerpUnclamped(a, this.float_0[m], this.widthFromParticle);
								int num5 = 0;
								for (int n = m + 1; n < particleCount; n++)
								{
									if (simulationSpace == ParticleSystemSimulationSpace.Local || simulationSpace == ParticleSystemSimulationSpace.Custom)
									{
										switch (scalingMode)
										{
										case ParticleSystemScalingMode.Hierarchy:
											vector5 = transform.TransformPoint(this.vector3_0[n]);
											break;
										case ParticleSystemScalingMode.Local:
											vector5.x = this.vector3_0[n].x * vector3.x;
											vector5.y = this.vector3_0[n].y * vector3.y;
											vector5.z = this.vector3_0[n].z * vector3.z;
											vector5 = rotation * vector5;
											vector5.x += vector2.x;
											vector5.y += vector2.y;
											vector5.z += vector2.z;
											break;
										case ParticleSystemScalingMode.Shape:
											vector5 = rotation * this.vector3_0[n];
											vector5.x += vector2.x;
											vector5.y += vector2.y;
											vector5.z += vector2.z;
											break;
										default:
											throw new NotSupportedException(string.Format("Unsupported scaling mode '{0}'.", scalingMode));
										}
									}
									Vector3 vector;
									vector.x = this.vector3_0[m].x - this.vector3_0[n].x;
									vector.y = this.vector3_0[m].y - this.vector3_0[n].y;
									vector.z = this.vector3_0[m].z - this.vector3_0[n].z;
									if (vector.x * vector.x + vector.y * vector.y + vector.z * vector.z <= num3)
									{
										LineRenderer lineRenderer2;
										if (num2 == num)
										{
											lineRenderer2 = UnityEngine.Object.Instantiate<LineRenderer>(this.lineRendererTemplate, this.transform_0, false);
											this.list_0.Add(lineRenderer2);
											num++;
										}
										lineRenderer2 = this.list_0[num2];
										lineRenderer2.enabled = true;
										lineRenderer2.SetPosition(0, vector4);
										lineRenderer2.SetPosition(1, vector5);
										lineRenderer2.startColor = startColor3;
										color2 = this.color_0[n];
										Color endColor3 = Color.LerpUnclamped(endColor, color2, this.colourFromParticle);
										endColor3.a = Mathf.LerpUnclamped(endColor.a, color2.a, this.alphaFromParticle);
										lineRenderer2.endColor = endColor3;
										lineRenderer2.startWidth = startWidth2;
										lineRenderer2.endWidth = Mathf.LerpUnclamped(a2, this.float_0[n], this.widthFromParticle);
										num2++;
										num5++;
										if (num5 == this.maxConnections || num2 == this.maxLineRenderers)
										{
											break;
										}
									}
								}
							}
						}
					}
					for (int num6 = num2; num6 < num; num6++)
					{
						if (this.list_0[num6].enabled)
						{
							this.list_0[num6].enabled = false;
						}
					}
				}
			}
		}

		// Token: 0x040058CE RID: 22734
		public float maxDistance = 1f;

		// Token: 0x040058CF RID: 22735
		public int maxConnections = 5;

		// Token: 0x040058D0 RID: 22736
		public int maxLineRenderers = 100;

		// Token: 0x040058D1 RID: 22737
		[Range(0f, 1f)]
		public float widthFromParticle = 0.125f;

		// Token: 0x040058D2 RID: 22738
		[Range(0f, 1f)]
		public float colourFromParticle = 1f;

		// Token: 0x040058D3 RID: 22739
		[Range(0f, 1f)]
		public float alphaFromParticle = 1f;

		// Token: 0x040058D4 RID: 22740
		private ParticleSystem particleSystem_0;

		// Token: 0x040058D5 RID: 22741
		private ParticleSystem.Particle[] particle_0;

		// Token: 0x040058D6 RID: 22742
		private Vector3[] vector3_0;

		// Token: 0x040058D7 RID: 22743
		private Color[] color_0;

		// Token: 0x040058D8 RID: 22744
		private float[] float_0;

		// Token: 0x040058D9 RID: 22745
		private ParticleSystem.MainModule mainModule_0;

		// Token: 0x040058DA RID: 22746
		public LineRenderer lineRendererTemplate;

		// Token: 0x040058DB RID: 22747
		private List<LineRenderer> list_0 = new List<LineRenderer>();

		// Token: 0x040058DC RID: 22748
		private Transform transform_0;

		// Token: 0x040058DD RID: 22749
		[Header("General Performance Settings")]
		[Range(0f, 1f)]
		public float delay;

		// Token: 0x040058DE RID: 22750
		private float float_1;

		// Token: 0x040058DF RID: 22751
		public bool alwaysUpdate;

		// Token: 0x040058E0 RID: 22752
		private bool bool_0;
	}
}
