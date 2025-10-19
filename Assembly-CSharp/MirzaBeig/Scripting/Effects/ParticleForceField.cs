using System;
using System.Collections.Generic;
using UnityEngine;

namespace MirzaBeig.Scripting.Effects
{
	// Token: 0x02000C8A RID: 3210
	public abstract class ParticleForceField : MonoBehaviour
	{
		// Token: 0x17000E18 RID: 3608
		// (get) Token: 0x06006375 RID: 25461 RVA: 0x001BA45F File Offset: 0x001B865F
		public float scaledRadius
		{
			get
			{
				return this.radius * base.transform.lossyScale.x;
			}
		}

		// Token: 0x06006376 RID: 25462 RVA: 0x001BA478 File Offset: 0x001B8678
		public virtual void Awake()
		{
		}

		// Token: 0x06006377 RID: 25463 RVA: 0x001BA47A File Offset: 0x001B867A
		public virtual void Start()
		{
			this.particleSystem_0 = base.GetComponent<ParticleSystem>();
		}

		// Token: 0x06006378 RID: 25464 RVA: 0x001BA488 File Offset: 0x001B8688
		public virtual void PerParticleSystemSetup()
		{
		}

		// Token: 0x06006379 RID: 25465 RVA: 0x001BA48A File Offset: 0x001B868A
		public virtual Vector3 GetForce()
		{
			return Vector3.zero;
		}

		// Token: 0x0600637A RID: 25466 RVA: 0x001BA491 File Offset: 0x001B8691
		public virtual void Update()
		{
		}

		// Token: 0x0600637B RID: 25467 RVA: 0x001BA493 File Offset: 0x001B8693
		public void AddParticleSystem(ParticleSystem particleSystem)
		{
			this._particleSystems.Add(particleSystem);
		}

		// Token: 0x0600637C RID: 25468 RVA: 0x001BA4A1 File Offset: 0x001B86A1
		public void RemoveParticleSystem(ParticleSystem particleSystem)
		{
			this._particleSystems.Remove(particleSystem);
		}

		// Token: 0x0600637D RID: 25469 RVA: 0x0041B6C0 File Offset: 0x004198C0
		public virtual void LateUpdate()
		{
			this.float_0 = this.scaledRadius;
			this.float_1 = this.float_0 * this.float_0;
			this.float_2 = this.force * Time.deltaTime;
			this.vector3_0 = base.transform.position + this.center;
			if (this._particleSystems.Count != 0)
			{
				if (this.list_0.Count != this._particleSystems.Count)
				{
					this.list_0.Clear();
					this.list_0.AddRange(this._particleSystems);
				}
				else
				{
					for (int i = 0; i < this._particleSystems.Count; i++)
					{
						this.list_0[i] = this._particleSystems[i];
					}
				}
			}
			else if (this.particleSystem_0)
			{
				if (this.list_0.Count == 1)
				{
					this.list_0[0] = this.particleSystem_0;
				}
				else
				{
					this.list_0.Clear();
					this.list_0.Add(this.particleSystem_0);
				}
			}
			else
			{
				this.list_0.Clear();
				this.list_0.AddRange(GClass870.FindUnityObjectsOfType<ParticleSystem>());
			}
			this.parameters = default(ParticleForceField.GetForceParameters);
			this.int_0 = this.list_0.Count;
			if (this.particle_0 == null || this.particle_0.Length < this.int_0)
			{
				this.particle_0 = new ParticleSystem.Particle[this.int_0][];
				this.mainModule_0 = new ParticleSystem.MainModule[this.int_0];
				this.renderer_0 = new Renderer[this.int_0];
				this.float_3 = new float[this.int_0];
				for (int j = 0; j < this.int_0; j++)
				{
					this.mainModule_0[j] = this.list_0[j].main;
					this.renderer_0[j] = this.list_0[j].GetComponent<Renderer>();
					this.float_3[j] = this.list_0[j].externalForces.multiplier;
				}
			}
			for (int k = 0; k < this.int_0; k++)
			{
				if (this.renderer_0[k].isVisible || this.alwaysUpdate)
				{
					int maxParticles = this.mainModule_0[k].maxParticles;
					if (this.particle_0[k] == null || this.particle_0[k].Length < maxParticles)
					{
						this.particle_0[k] = new ParticleSystem.Particle[maxParticles];
					}
					this.currentParticleSystem = this.list_0[k];
					this.PerParticleSystemSetup();
					int particles = this.currentParticleSystem.GetParticles(this.particle_0[k]);
					ParticleSystemSimulationSpace simulationSpace = this.mainModule_0[k].simulationSpace;
					ParticleSystemScalingMode scalingMode = this.mainModule_0[k].scalingMode;
					Transform transform = this.currentParticleSystem.transform;
					Transform customSimulationSpace = this.mainModule_0[k].customSimulationSpace;
					if (simulationSpace == ParticleSystemSimulationSpace.World)
					{
						for (int l = 0; l < particles; l++)
						{
							this.parameters.particlePosition = this.particle_0[k][l].position;
							this.parameters.scaledDirectionToForceFieldCenter.x = this.vector3_0.x - this.parameters.particlePosition.x;
							this.parameters.scaledDirectionToForceFieldCenter.y = this.vector3_0.y - this.parameters.particlePosition.y;
							this.parameters.scaledDirectionToForceFieldCenter.z = this.vector3_0.z - this.parameters.particlePosition.z;
							this.parameters.distanceToForceFieldCenterSqr = this.parameters.scaledDirectionToForceFieldCenter.sqrMagnitude;
							if (this.parameters.distanceToForceFieldCenterSqr < this.float_1)
							{
								float time = this.parameters.distanceToForceFieldCenterSqr / this.float_1;
								float num = this.forceOverDistance.Evaluate(time);
								Vector3 vector = this.GetForce();
								float num2 = this.float_2 * num * this.float_3[k];
								vector.x *= num2;
								vector.y *= num2;
								vector.z *= num2;
								Vector3 velocity = this.particle_0[k][l].velocity;
								velocity.x += vector.x;
								velocity.y += vector.y;
								velocity.z += vector.z;
								this.particle_0[k][l].velocity = velocity;
							}
						}
					}
					else
					{
						Vector3 b = Vector3.zero;
						Quaternion rotation = Quaternion.identity;
						Vector3 vector2 = Vector3.one;
						Transform transform2 = transform;
						if (simulationSpace != ParticleSystemSimulationSpace.Local)
						{
							if (simulationSpace != ParticleSystemSimulationSpace.Custom)
							{
								throw new NotSupportedException(string.Format("Unsupported scaling mode '{0}'.", simulationSpace));
							}
							transform2 = customSimulationSpace;
							b = transform2.position;
							rotation = transform2.rotation;
							vector2 = transform2.localScale;
						}
						else
						{
							b = transform2.position;
							rotation = transform2.rotation;
							vector2 = transform2.localScale;
						}
						for (int m = 0; m < particles; m++)
						{
							this.parameters.particlePosition = this.particle_0[k][m].position;
							if (simulationSpace == ParticleSystemSimulationSpace.Local || simulationSpace == ParticleSystemSimulationSpace.Custom)
							{
								switch (scalingMode)
								{
								case ParticleSystemScalingMode.Hierarchy:
									this.parameters.particlePosition = transform2.TransformPoint(this.particle_0[k][m].position);
									break;
								case ParticleSystemScalingMode.Local:
									this.parameters.particlePosition = Vector3.Scale(this.parameters.particlePosition, vector2);
									this.parameters.particlePosition = rotation * this.parameters.particlePosition;
									this.parameters.particlePosition = this.parameters.particlePosition + b;
									break;
								case ParticleSystemScalingMode.Shape:
									this.parameters.particlePosition = rotation * this.parameters.particlePosition;
									this.parameters.particlePosition = this.parameters.particlePosition + b;
									break;
								default:
									throw new NotSupportedException(string.Format("Unsupported scaling mode '{0}'.", scalingMode));
								}
							}
							this.parameters.scaledDirectionToForceFieldCenter.x = this.vector3_0.x - this.parameters.particlePosition.x;
							this.parameters.scaledDirectionToForceFieldCenter.y = this.vector3_0.y - this.parameters.particlePosition.y;
							this.parameters.scaledDirectionToForceFieldCenter.z = this.vector3_0.z - this.parameters.particlePosition.z;
							this.parameters.distanceToForceFieldCenterSqr = this.parameters.scaledDirectionToForceFieldCenter.sqrMagnitude;
							if (this.parameters.distanceToForceFieldCenterSqr < this.float_1)
							{
								float time2 = this.parameters.distanceToForceFieldCenterSqr / this.float_1;
								float num3 = this.forceOverDistance.Evaluate(time2);
								Vector3 vector3 = this.GetForce();
								float num4 = this.float_2 * num3 * this.float_3[k];
								vector3.x *= num4;
								vector3.y *= num4;
								vector3.z *= num4;
								if (simulationSpace == ParticleSystemSimulationSpace.Local || simulationSpace == ParticleSystemSimulationSpace.Custom)
								{
									switch (scalingMode)
									{
									case ParticleSystemScalingMode.Hierarchy:
										vector3 = transform2.InverseTransformVector(vector3);
										break;
									case ParticleSystemScalingMode.Local:
										vector3 = Quaternion.Inverse(rotation) * vector3;
										vector3 = Vector3.Scale(vector3, new Vector3(1f / vector2.x, 1f / vector2.y, 1f / vector2.z));
										break;
									case ParticleSystemScalingMode.Shape:
										vector3 = Quaternion.Inverse(rotation) * vector3;
										break;
									default:
										throw new NotSupportedException(string.Format("Unsupported scaling mode '{0}'.", scalingMode));
									}
								}
								Vector3 velocity2 = this.particle_0[k][m].velocity;
								velocity2.x += vector3.x;
								velocity2.y += vector3.y;
								velocity2.z += vector3.z;
								this.particle_0[k][m].velocity = velocity2;
							}
						}
					}
					this.currentParticleSystem.SetParticles(this.particle_0[k], particles);
				}
			}
		}

		// Token: 0x0600637E RID: 25470 RVA: 0x001BA4B0 File Offset: 0x001B86B0
		public void OnApplicationQuit()
		{
		}

		// Token: 0x0600637F RID: 25471 RVA: 0x001BA4B2 File Offset: 0x001B86B2
		public virtual void OnDrawGizmosSelected()
		{
			Gizmos.color = Color.green;
			Gizmos.DrawWireSphere(base.transform.position + this.center, this.scaledRadius);
		}

		// Token: 0x06006380 RID: 25472 RVA: 0x0041BF54 File Offset: 0x0041A154
		public ParticleForceField()
		{
		}

		// Token: 0x040058A4 RID: 22692
		[Header("Common Controls")]
		[Tooltip("Force field spherical range.")]
		public float radius = float.PositiveInfinity;

		// Token: 0x040058A5 RID: 22693
		[Tooltip("Maximum baseline force.")]
		public float force = 5f;

		// Token: 0x040058A6 RID: 22694
		[Tooltip("Internal force field position offset.")]
		public Vector3 center = Vector3.zero;

		// Token: 0x040058A7 RID: 22695
		private float float_0;

		// Token: 0x040058A8 RID: 22696
		private float float_1;

		// Token: 0x040058A9 RID: 22697
		private float float_2;

		// Token: 0x040058AA RID: 22698
		private Vector3 vector3_0;

		// Token: 0x040058AB RID: 22699
		private float[] float_3;

		// Token: 0x040058AC RID: 22700
		[Tooltip("Force scale as determined by distance to individual particles.")]
		public AnimationCurve forceOverDistance = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 1f),
			new Keyframe(1f, 1f)
		});

		// Token: 0x040058AD RID: 22701
		private ParticleSystem particleSystem_0;

		// Token: 0x040058AE RID: 22702
		[Tooltip("If nothing no particle systems are assigned, this force field will operate globally on ALL particle systems in the scene (NOT recommended).\n\nIf attached to a particle system, the force field will operate only on that system.\n\nIf specific particle systems are assigned, then the force field will operate on those systems only, even if attached to a particle system.")]
		public List<ParticleSystem> _particleSystems;

		// Token: 0x040058AF RID: 22703
		private int int_0;

		// Token: 0x040058B0 RID: 22704
		private List<ParticleSystem> list_0 = new List<ParticleSystem>();

		// Token: 0x040058B1 RID: 22705
		private ParticleSystem.Particle[][] particle_0;

		// Token: 0x040058B2 RID: 22706
		private ParticleSystem.MainModule[] mainModule_0;

		// Token: 0x040058B3 RID: 22707
		private Renderer[] renderer_0;

		// Token: 0x040058B4 RID: 22708
		protected ParticleSystem currentParticleSystem;

		// Token: 0x040058B5 RID: 22709
		protected ParticleForceField.GetForceParameters parameters;

		// Token: 0x040058B6 RID: 22710
		[Tooltip("If TRUE, update even if target particle system(s) are invisible/offscreen.\n\nIf FALSE, update only if particles of the target system(s) are visible/onscreen.")]
		public bool alwaysUpdate;

		// Token: 0x02002755 RID: 10069
		public struct GetForceParameters
		{
			// Token: 0x0400E444 RID: 58436
			public float distanceToForceFieldCenterSqr;

			// Token: 0x0400E445 RID: 58437
			public Vector3 scaledDirectionToForceFieldCenter;

			// Token: 0x0400E446 RID: 58438
			public Vector3 particlePosition;
		}
	}
}
