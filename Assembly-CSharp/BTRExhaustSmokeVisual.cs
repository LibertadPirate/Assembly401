using System;
using UnityEngine;

// Token: 0x0200086F RID: 2159
public class BTRExhaustSmokeVisual : MonoBehaviour
{
	// Token: 0x060045CB RID: 17867 RVA: 0x00386250 File Offset: 0x00384450
	public void SetProperties(Vector2 lifetimeMinMax, Vector2 sizeMinMax, float rate, float speed, Color color)
	{
		ParticleSystem.MinMaxCurve lifetime = new ParticleSystem.MinMaxCurve(lifetimeMinMax.x, lifetimeMinMax.y);
		ParticleSystem.MinMaxCurve size = new ParticleSystem.MinMaxCurve(sizeMinMax.x, sizeMinMax.y);
		this.method_1(lifetime, size, rate, speed, color);
	}

	// Token: 0x060045CC RID: 17868 RVA: 0x00386290 File Offset: 0x00384490
	public void SetProperties(Vector2 lifetimeMinMax, float rate)
	{
		ParticleSystem.MinMaxCurve lifetime = new ParticleSystem.MinMaxCurve(lifetimeMinMax.x, lifetimeMinMax.y);
		this.method_0(lifetime, rate);
	}

	// Token: 0x060045CD RID: 17869 RVA: 0x003862B8 File Offset: 0x003844B8
	public void method_0(ParticleSystem.MinMaxCurve lifetime, float rate)
	{
		this._particleSystem.main.startLifetime = lifetime;
		this._particleSystem.emission.rateOverTime = rate;
	}

	// Token: 0x060045CE RID: 17870 RVA: 0x003862F4 File Offset: 0x003844F4
	public void method_1(ParticleSystem.MinMaxCurve lifetime, ParticleSystem.MinMaxCurve size, float rate, float speed, Color color)
	{
		ParticleSystem.MainModule main = this._particleSystem.main;
		main.startLifetime = lifetime;
		main.startColor = color;
		main.startSize = size;
		this._particleSystem.emission.rateOverTime = rate;
		this._particleSystem.limitVelocityOverLifetime.limit = speed;
	}

	// Token: 0x04003A45 RID: 14917
	[SerializeField]
	private ParticleSystem _particleSystem;
}
