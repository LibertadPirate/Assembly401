using System;

// Token: 0x020004C4 RID: 1220
[Serializable]
public class BotGlobalsChangeSettings
{
	// Token: 0x0600290D RID: 10509 RVA: 0x00191F61 File Offset: 0x00190161
	public void Update()
	{
	}

	// Token: 0x04001ECC RID: 7884
	[GAttribute4("коэфициент дальности видимости когда внутри дыма")]
	public float SMOKE_VISION_DIST = 0.6f;

	// Token: 0x04001ECD RID: 7885
	[GAttribute4("коэфициент скорости замечания когда внутри дыма")]
	public float SMOKE_GAIN_SIGHT = 0.625f;

	// Token: 0x04001ECE RID: 7886
	[GAttribute4("коэфициент точности когда внутри дыма")]
	public float SMOKE_SCATTERING = 1.6f;

	// Token: 0x04001ECF RID: 7887
	[GAttribute4("коэфициент скорости прицеливания когда внутри дыма")]
	public float SMOKE_PRECICING = 1.6f;

	// Token: 0x04001ED0 RID: 7888
	[GAttribute4("коэфициент слышимости дальности когда внутри дыма")]
	public float SMOKE_HEARING = 1f;

	// Token: 0x04001ED1 RID: 7889
	[GAttribute4("коэфициент скорости прицеливания когда внутри дыма")]
	public float SMOKE_ACCURATY = 1.6f;

	// Token: 0x04001ED2 RID: 7890
	[GAttribute4("коэфициент шанса лечь в случае опастности внезапной когда внутри дыма")]
	public float SMOKE_LAY_CHANCE = 1.6f;

	// Token: 0x04001ED3 RID: 7891
	[GAttribute4("коэфициент дальности видимости когда ослеплен")]
	public float FLASH_VISION_DIST = 0.2f;

	// Token: 0x04001ED4 RID: 7892
	[GAttribute4("коэфициент скорости замечания когда ослеплен")]
	public float FLASH_GAIN_SIGHT = 0.55f;

	// Token: 0x04001ED5 RID: 7893
	[GAttribute4("коэфициент точности когда ослеплен")]
	public float FLASH_SCATTERING = 1.6f;

	// Token: 0x04001ED6 RID: 7894
	[GAttribute4("коэфициент скорости прицеливания когда ослеплен")]
	public float FLASH_PRECICING = 1.6f;

	// Token: 0x04001ED7 RID: 7895
	[GAttribute4("коэфициент слышимости дальности когда ослеплен")]
	public float FLASH_HEARING = 1f;

	// Token: 0x04001ED8 RID: 7896
	[GAttribute4("коэфициент скорости прицеливания когда ослеплен")]
	public float FLASH_ACCURATY = 1.6f;

	// Token: 0x04001ED9 RID: 7897
	[GAttribute4("коэфициент шанса лечь в случае опастности внезапной когда ослеплен")]
	public float FLASH_LAY_CHANCE = 1f;

	// Token: 0x04001EDA RID: 7898
	[GAttribute4("коэфициент дальности слышимости когда оглушен")]
	public float STUN_HEARING = 0.6f;

	// Token: 0x04001EDB RID: 7899
	[GAttribute4("Бот невидим на клиенте. Используется, например, для бота, управляющего башней БТРа")]
	public bool INVISIBLE_ON_CLIENT;
}
