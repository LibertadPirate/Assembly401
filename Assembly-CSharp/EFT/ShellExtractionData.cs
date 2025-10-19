using System;
using UnityEngine;

namespace EFT
{
	// Token: 0x0200111A RID: 4378
	public class ShellExtractionData : MonoBehaviour
	{
		// Token: 0x06008884 RID: 34948 RVA: 0x001D2E3F File Offset: 0x001D103F
		public Vector3 GetMisfireRotationVector()
		{
			return this.MisfireSettings.GetRandomRotation();
		}

		// Token: 0x06008885 RID: 34949 RVA: 0x001D2E4C File Offset: 0x001D104C
		public Vector3 GetMisfireAdditionalForce()
		{
			return this.MisfireSettings.GetRandomForce();
		}

		// Token: 0x06008886 RID: 34950 RVA: 0x001D2E59 File Offset: 0x001D1059
		public float GetMisfireShellForceMultiplier()
		{
			return this.MisfireSettings.ShellForceMultiplier;
		}

		// Token: 0x06008887 RID: 34951 RVA: 0x001D2E66 File Offset: 0x001D1066
		public Vector3 GetShotRotationVector()
		{
			return this.ShotSettings.GetRandomRotation();
		}

		// Token: 0x06008888 RID: 34952 RVA: 0x001D2E73 File Offset: 0x001D1073
		public Vector3 GetShotAdditionalForce()
		{
			return this.ShotSettings.GetRandomForce();
		}

		// Token: 0x06008889 RID: 34953 RVA: 0x001D2E80 File Offset: 0x001D1080
		public float GetShotShellForceMultiplier()
		{
			return this.ShotSettings.ShellForceMultiplier;
		}

		// Token: 0x0600888A RID: 34954 RVA: 0x001D2E8D File Offset: 0x001D108D
		public Vector3 GetJamRotationVector()
		{
			return this.JamSettings.GetRandomRotation();
		}

		// Token: 0x0600888B RID: 34955 RVA: 0x001D2E9A File Offset: 0x001D109A
		public Vector3 GetJamAdditionalForce()
		{
			return this.JamSettings.GetRandomForce();
		}

		// Token: 0x0600888C RID: 34956 RVA: 0x001D2EA7 File Offset: 0x001D10A7
		public float GetJamShellForceMultiplier()
		{
			return this.JamSettings.ShellForceMultiplier;
		}

		// Token: 0x0600888D RID: 34957 RVA: 0x001D2EB4 File Offset: 0x001D10B4
		public Vector3 PatronExtractionVector()
		{
			return this.PatronExtractionSettings.GetRandomRotation();
		}

		// Token: 0x0600888E RID: 34958 RVA: 0x001D2EC1 File Offset: 0x001D10C1
		public Vector3 PatronExtractionAdditionalForce()
		{
			return this.PatronExtractionSettings.GetRandomForce();
		}

		// Token: 0x0600888F RID: 34959 RVA: 0x001D2ECE File Offset: 0x001D10CE
		public float PatronExtractionForceMultiplier()
		{
			return this.PatronExtractionSettings.ShellForceMultiplier;
		}

		// Token: 0x040071A9 RID: 29097
		public ShellExtractionData.ExtractionSettings ShotSettings;

		// Token: 0x040071AA RID: 29098
		public ShellExtractionData.ExtractionSettings MisfireSettings;

		// Token: 0x040071AB RID: 29099
		public ShellExtractionData.ExtractionSettings JamSettings;

		// Token: 0x040071AC RID: 29100
		public ShellExtractionData.ExtractionSettings PatronExtractionSettings;

		// Token: 0x02002A12 RID: 10770
		[Serializable]
		public struct ExtractionSettings
		{
			// Token: 0x0601288A RID: 75914 RVA: 0x00689F20 File Offset: 0x00688120
			public Vector3 GetRandomForce()
			{
				return new Vector3(UnityEngine.Random.Range(this.ShellsForceXRange.x, this.ShellsForceXRange.y), UnityEngine.Random.Range(this.ShellsForceYRange.x, this.ShellsForceYRange.y), UnityEngine.Random.Range(this.ShellsForceZRange.x, this.ShellsForceZRange.y));
			}

			// Token: 0x0601288B RID: 75915 RVA: 0x00689F84 File Offset: 0x00688184
			public Vector3 GetRandomRotation()
			{
				return new Vector3(UnityEngine.Random.Range(this.ShellsRotationRangeX.x, this.ShellsRotationRangeX.y), UnityEngine.Random.Range(this.ShellsRotationRangeY.x, this.ShellsRotationRangeY.y), UnityEngine.Random.Range(this.ShellsRotationRangeZ.x, this.ShellsRotationRangeZ.y));
			}

			// Token: 0x0400EF80 RID: 61312
			public Vector2 ShellsForceXRange;

			// Token: 0x0400EF81 RID: 61313
			public Vector2 ShellsForceYRange;

			// Token: 0x0400EF82 RID: 61314
			public Vector2 ShellsForceZRange;

			// Token: 0x0400EF83 RID: 61315
			public Vector2 ShellsRotationRangeX;

			// Token: 0x0400EF84 RID: 61316
			public Vector2 ShellsRotationRangeY;

			// Token: 0x0400EF85 RID: 61317
			public Vector2 ShellsRotationRangeZ;

			// Token: 0x0400EF86 RID: 61318
			public float ShellForceMultiplier;
		}
	}
}
