using System;

// Token: 0x020004C9 RID: 1225
[Serializable]
public class BotGlobalsScatteringSettings
{
	// Token: 0x06002917 RID: 10519 RVA: 0x0031AA64 File Offset: 0x00318C64
	public BotGlobalsScatteringSettings()
	{
		this.Update();
	}

	// Token: 0x06002918 RID: 10520 RVA: 0x00191F7A File Offset: 0x0019017A
	public void Update()
	{
		this.DIST_FROM_OLD_POINT_TO_NOT_AIM_SQRT = this.DIST_FROM_OLD_POINT_TO_NOT_AIM * this.DIST_FROM_OLD_POINT_TO_NOT_AIM;
	}

	// Token: 0x04001FF4 RID: 8180
	[GAttribute4(" [метры на расстояние]\tМинимальный угол разброса")]
	public float MinScatter = 0.03f;

	// Token: 0x04001FF5 RID: 8181
	[GAttribute4(" [метры на расстояние]\tРабочий угол разброса")]
	public float WorkingScatter = 0.15f;

	// Token: 0x04001FF6 RID: 8182
	[GAttribute4("[метры на расстояние]\tМаксимальный угол разброса")]
	public float MaxScatter = 0.4f;

	// Token: 0x04001FF7 RID: 8183
	[GAttribute4(" [метры на расстояние]/сек\tСкорость схождения угла разброса")]
	public float SpeedUp = 0.3f;

	// Token: 0x04001FF8 RID: 8184
	[GAttribute4("  Float\tКоэффициент на который умножается скорость схождения угла разброса при прицеливании. Больше лучше")]
	public float SpeedUpAim = 1.4f;

	// Token: 0x04001FF9 RID: 8185
	[GAttribute4("   Попугаи/сек\tСкорость расхождения угла разброса. Больше лучше")]
	public float SpeedDown = -0.3f;

	// Token: 0x04001FFA RID: 8186
	[GAttribute4("   Попугаи/сек\tСкорость бота после которой начинается замедление схождения угла разброса")]
	public float ToSlowBotSpeed = 1.5f;

	// Token: 0x04001FFB RID: 8187
	[GAttribute4("   Попугаи/сек\tСкорость бота после которой начинается останавливается схождение угла разброса")]
	public float ToLowBotSpeed = 2.4f;

	// Token: 0x04001FFC RID: 8188
	[GAttribute4(" Попугаи/сек Скорость бота после которой начинается расхождение угла разброса")]
	public float ToUpBotSpeed = 3.6f;

	// Token: 0x04001FFD RID: 8189
	[GAttribute4("Коэфициент. Больше хуже. Насколько изменится скорсоть сведения если удельная скорость (ToSlowBotSpeed,ToLowBotSpeed) в этом промежутке")]
	public float MovingSlowCoef = 1.5f;

	// Token: 0x04001FFE RID: 8190
	[GAttribute4("  Градусы/сек\tСкорость поворота бота после которой начинается расхождение угла разброса")]
	public float ToLowBotAngularSpeed = 80f;

	// Token: 0x04001FFF RID: 8191
	[GAttribute4("")]
	public float ToStopBotAngularSpeed = 40f;

	// Token: 0x04002000 RID: 8192
	[GAttribute4("   Градусы\tНа сколько расходится угол разброса бота при попадании по нему умноженное на урон.")]
	public float FromShot = 0.001f;

	// Token: 0x04002001 RID: 8193
	[GAttribute4(" Float\tМножитель на сколько быстрей будет сходиться значение ScatterSpeed при использовании трассирующих пуль")]
	public float TracerCoef = 1.3f;

	// Token: 0x04002002 RID: 8194
	[GAttribute4(" Float\tКоэффициент изменения минимального круга точности  при выбитой руке")]
	public float HandDamageScatteringMinMax = 0.7f;

	// Token: 0x04002003 RID: 8195
	[GAttribute4(" Float kоэффициент скорости схождения угла прицеливания при выбитой руке")]
	public float HandDamageAccuracySpeed = 1.3f;

	// Token: 0x04002004 RID: 8196
	[GAttribute4("   Float\tКоэффициент изменения рабочего круга точности при кровотечении")]
	public float BloodFall = 1.45f;

	// Token: 0x04002005 RID: 8197
	[GAttribute4(" В процентах\tКоличество оставшихся патронов для перехода в состояние экономии патронов 0_1")]
	public float Caution = 0.3f;

	// Token: 0x04002006 RID: 8198
	[GAttribute4("  Float\tКоэффициент изменения предпочтительного круга точности в режиме экономии патронов")]
	public float ToCaution = 0.6f;

	// Token: 0x04002007 RID: 8199
	[GAttribute4("  Float\tКоэффициент контроля отдачи зависящий от отдачи оружия. Увеличивает текущий круг при вылете пули из ствола. Для одиночных выстрелов.")]
	public float RecoilControlCoefShootDone = 0.0003f;

	// Token: 0x04002008 RID: 8200
	[GAttribute4("  Float\tКоэффициент контроля отдачи зависящий от отдачи оружия. Увеличивает текущий круг при вылете пули из ствола. для автоматического огня")]
	public float RecoilControlCoefShootDoneAuto = 0.00015f;

	// Token: 0x04002009 RID: 8201
	[GAttribute4("Попугаи. Как высоко подскакивает при амплитуде прицел")]
	public float AMPLITUDE_FACTOR = 0.25f;

	// Token: 0x0400200A RID: 8202
	[GAttribute4("Попугаи. Скорость амплитуды прицеливания")]
	public float AMPLITUDE_SPEED = 0.1f;

	// Token: 0x0400200B RID: 8203
	[GAttribute4("Метры. Дистанция от новой точки прицеливая до старой, если больше чем Х то бот автоматически считает что он неприцелился независимо не от чего остального.")]
	public float DIST_FROM_OLD_POINT_TO_NOT_AIM = 15f;

	// Token: 0x0400200C RID: 8204
	[GAttribute4("")]
	public float DIST_FROM_OLD_POINT_TO_NOT_AIM_SQRT;

	// Token: 0x0400200D RID: 8205
	[GAttribute4("Метры. Если точка прицеливания ближе чем Х то бот не будет стрелять")]
	public float DIST_NOT_TO_SHOOT = 0.3f;

	// Token: 0x0400200E RID: 8206
	[GAttribute4("В момент смены положения текущий круг сведения увеличится на Х*степень смены положения")]
	public float PoseChnageCoef = 0.1f;

	// Token: 0x0400200F RID: 8207
	[GAttribute4(" В момент смены положения на лежа/нележа текущий круг сведения увеличится на Х")]
	public float LayFactor = 0.1f;

	// Token: 0x04002010 RID: 8208
	[GAttribute4("насколько вверх подбрасывает ствол. Коэфициент от отдачи оружия.")]
	public float RecoilYCoef = 0.0005f;

	// Token: 0x04002011 RID: 8209
	[GAttribute4("Скорость снижения отдачи вверх")]
	public float RecoilYCoefSppedDown = -0.52f;

	// Token: 0x04002012 RID: 8210
	[GAttribute4("насколько максимально может подняться отдача.")]
	public float RecoilYMax = 1f;
}
