using System;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

// Token: 0x02000705 RID: 1797
public class FireworkController : MonoBehaviour
{
	// Token: 0x06003B56 RID: 15190 RVA: 0x0035E0B0 File Offset: 0x0035C2B0
	public void Update()
	{
		if (this._particleSystem.particleCount == 0)
		{
			return;
		}
		NativeArray<ParticleSystem.Particle> particles = new NativeArray<ParticleSystem.Particle>(this._particleSystem.particleCount, Allocator.Temp, NativeArrayOptions.ClearMemory);
		this._particleSystem.GetParticles(particles, this._particleSystem.particleCount);
		for (int i = 0; i < this._particleSystem.particleCount; i++)
		{
			if (particles[i].remainingLifetime <= Time.deltaTime)
			{
				UnityEngine.Object.Instantiate<ParticleSystem>(this._customSubEmitter, this._particleSystem.transform.TransformPoint(particles[i].position), quaternion.identity).Play();
			}
		}
	}

	// Token: 0x040030CD RID: 12493
	[SerializeField]
	private ParticleSystem _particleSystem;

	// Token: 0x040030CE RID: 12494
	[SerializeField]
	private ParticleSystem _customSubEmitter;
}
