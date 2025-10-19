using System;

// Token: 0x02000556 RID: 1366
[GAttribute29]
[Serializable]
public class ClassTransformSync
{
	// Token: 0x06002C68 RID: 11368 RVA: 0x00326F18 File Offset: 0x00325118
	public GStruct138 ToUnity()
	{
		return new GStruct138
		{
			Position = this.Position.ToUnityVector3(),
			Rotation = this.Rotation.ToUnityQuaternion()
		};
	}

	// Token: 0x06002C69 RID: 11369 RVA: 0x00194330 File Offset: 0x00192530
	public static ClassTransformSync FromUnity(GStruct138 transformSync)
	{
		return new ClassTransformSync
		{
			Position = transformSync.Position,
			Rotation = transformSync.Rotation
		};
	}

	// Token: 0x06002C6A RID: 11370 RVA: 0x00326F54 File Offset: 0x00325154
	public static GStruct138[] ToUnity(ClassTransformSync[] syncs)
	{
		GStruct138[] array = new GStruct138[syncs.Length];
		for (int i = 0; i < syncs.Length; i++)
		{
			ClassTransformSync classTransformSync = syncs[i];
			array[i] = classTransformSync.ToUnity();
		}
		return array;
	}

	// Token: 0x06002C6B RID: 11371 RVA: 0x00326F8C File Offset: 0x0032518C
	public static ClassTransformSync[] FromUnity(GStruct138[] syncs)
	{
		ClassTransformSync[] array = new ClassTransformSync[syncs.Length];
		for (int i = 0; i < syncs.Length; i++)
		{
			GStruct138 transformSync = syncs[i];
			array[i] = ClassTransformSync.FromUnity(transformSync);
		}
		return array;
	}

	// Token: 0x04002363 RID: 9059
	public ClassVector3 Position;

	// Token: 0x04002364 RID: 9060
	public ClassQuaternion Rotation;
}
