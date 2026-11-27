; PluginVersion reader in the actual macOS ARM64 BenchmarkDotNet executable, .NET 10.0.3.
0000000100c0b400 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6>:
100c0b400:     	sub	sp, sp, #0xf0
100c0b404:     	stp	d15, d14, [sp, #0x70]
100c0b408:     	stp	d13, d12, [sp, #0x80]
100c0b40c:     	stp	d11, d10, [sp, #0x90]
100c0b410:     	stp	d9, d8, [sp, #0xa0]
100c0b414:     	stp	x24, x23, [sp, #0xb0]
100c0b418:     	stp	x22, x21, [sp, #0xc0]
100c0b41c:     	stp	x20, x19, [sp, #0xd0]
100c0b420:     	stp	x29, x30, [sp, #0xe0]
100c0b424:     	add	x29, sp, #0xe0
100c0b428:     	sub	x9, x29, #0xd8
100c0b42c:     	movi.16b	v16, #0x0
100c0b430:     	stp	q16, q16, [x9]
100c0b434:     	stp	q16, q16, [x9, #0x20]
100c0b438:     	stp	q16, q16, [x9, #0x40]
100c0b43c:     	str	xzr, [x9, #0x60]
100c0b440:     	mov	x19, x0
100c0b444:     	ldr	w0, [x19, #0x18]
100c0b448:     	ldr	w1, [x19, #0x10]
100c0b44c:     	cmp	w0, w1
100c0b450:     	b.ge	0x100c0b478 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x78>
100c0b454:     	ldr	w20, [x19, #0x1c]
100c0b458:     	ldr	w0, [x19, #0x8]
100c0b45c:     	cmp	w20, w0
100c0b460:     	b.hs	0x100c0b478 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x78>
100c0b464:     	asr	w0, w20, #0
100c0b468:     	ldr	x1, [x19]
100c0b46c:     	ldrb	w0, [x1, w0, uxtw #0]
100c0b470:     	cmp	w0, #0x7b
100c0b474:     	b.eq	0x100c0b484 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x84>
100c0b478:     	mov	x0, x19
100c0b47c:     	bl	0x1001ed580 <_JsonSkim_JsonSkim_ProjectionReader__Fail>
100c0b480:     	b	0x100c0b48c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x8c>
100c0b484:     	add	w0, w20, #0x1
100c0b488:     	str	w0, [x19, #0x1c]
100c0b48c:     	ldr	w0, [x19, #0x18]
100c0b490:     	cmp	w0, #0x40
100c0b494:     	b.lt	0x100c0b4a0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xa0>
100c0b498:     	bl	0x100e55030 <_S_P_CoreLib_System_Runtime_CompilerServices_RuntimeHelpers__TryEnsureSufficientExecutionStack>
100c0b49c:     	cbz	w0, 0x100c0bd68 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x968>
100c0b4a0:     	ldp	w0, w1, [x19, #0x18]
100c0b4a4:     	add	w0, w0, #0x1
100c0b4a8:     	str	w0, [x19, #0x18]
100c0b4ac:     	stp	xzr, xzr, [sp, #0x60]
100c0b4b0:     	ldr	w0, [x19, #0x8]
100c0b4b4:     	cmp	w1, w0
100c0b4b8:     	b.hs	0x100c0b570 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x170>
100c0b4bc:     	ldr	x2, [x19]
100c0b4c0:     	ldrb	w3, [x2, w1, uxtw #0]
100c0b4c4:     	cmp	w3, #0x20
100c0b4c8:     	b.gt	0x100c0b570 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x170>
100c0b4cc:     	ldr	w3, [x19, #0x8]
100c0b4d0:     	cmp	w1, w3
100c0b4d4:     	b.ge	0x100c0b56c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x16c>
100c0b4d8:     	b	0x100c0b548 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x148>
100c0b4dc:     	sub	w3, w0, #0x8
100c0b4e0:     	cmp	w1, w3
100c0b4e4:     	b.le	0x100c0b4f0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xf0>
100c0b4e8:     	add	w1, w1, #0x1
100c0b4ec:     	b	0x100c0b53c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x13c>
100c0b4f0:     	ldp	x3, x4, [x19]
100c0b4f4:     	stp	x3, x4, [sp, #0x48]
100c0b4f8:     	ldr	w3, [sp, #0x50]
100c0b4fc:     	sub	w3, w3, w1
100c0b500:     	mov	w4, w1
100c0b504:     	add	x4, x4, w3, uxtw
100c0b508:     	ldr	w5, [sp, #0x50]
100c0b50c:     	cmp	x4, x5
100c0b510:     	b.hi	0x100c0bd90 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x990>
100c0b514:     	ldr	x4, [sp, #0x48]
100c0b518:     	mov	w5, w1
100c0b51c:     	add	x4, x4, x5
100c0b520:     	cmp	w3, #0x8
100c0b524:     	b.lt	0x100c0bd98 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x998>
100c0b528:     	ldr	x3, [x4]
100c0b52c:     	eor	x3, x3, #0x2020202020202020
100c0b530:     	rbit	x3, x3
100c0b534:     	clz	x3, x3
100c0b538:     	add	w1, w1, w3, asr #3
100c0b53c:     	ldr	w3, [x19, #0x8]
100c0b540:     	cmp	w1, w3
100c0b544:     	b.ge	0x100c0b56c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x16c>
100c0b548:     	cmp	w1, w0
100c0b54c:     	b.hs	0x100c0bda4 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x9a4>
100c0b550:     	ldrb	w3, [x2, w1, uxtw #0]
100c0b554:     	cmp	w3, #0x20
100c0b558:     	b.eq	0x100c0b4dc <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xdc>
100c0b55c:     	sub	w4, w3, #0x9
100c0b560:     	cmp	w4, #0x1
100c0b564:     	ccmp	w3, #0xd, #0x4, hi
100c0b568:     	b.eq	0x100c0b4e8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xe8>
100c0b56c:     	str	w1, [x19, #0x1c]
100c0b570:     	ldr	w20, [x19, #0x1c]
100c0b574:     	ldr	w0, [x19, #0x8]
100c0b578:     	cmp	w20, w0
100c0b57c:     	b.hs	0x100c0b678 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x278>
100c0b580:     	asr	w0, w20, #0
100c0b584:     	ldr	w1, [x19, #0x8]
100c0b588:     	cmp	w0, w1
100c0b58c:     	b.hs	0x100c0bda4 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x9a4>
100c0b590:     	ldr	x1, [x19]
100c0b594:     	ldrb	w0, [x1, w0, uxtw #0]
100c0b598:     	cmp	w0, #0x7d
100c0b59c:     	b.ne	0x100c0b678 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x278>
100c0b5a0:     	add	w0, w20, #0x1
100c0b5a4:     	str	w0, [x19, #0x1c]
100c0b5a8:     	ldr	w0, [x19, #0x18]
100c0b5ac:     	sub	w0, w0, #0x1
100c0b5b0:     	str	w0, [x19, #0x18]
100c0b5b4:     	ldp	x0, x1, [sp, #0x60]
100c0b5b8:     	ldp	x29, x30, [sp, #0xe0]
100c0b5bc:     	ldp	x20, x19, [sp, #0xd0]
100c0b5c0:     	ldp	x22, x21, [sp, #0xc0]
100c0b5c4:     	ldp	x24, x23, [sp, #0xb0]
100c0b5c8:     	ldp	d9, d8, [sp, #0xa0]
100c0b5cc:     	ldp	d11, d10, [sp, #0x90]
100c0b5d0:     	ldp	d13, d12, [sp, #0x80]
100c0b5d4:     	ldp	d15, d14, [sp, #0x70]
100c0b5d8:     	add	sp, sp, #0xf0
100c0b5dc:     	ret
100c0b5e0:     	sub	w1, w1, #0x8
100c0b5e4:     	cmp	w0, w1
100c0b5e8:     	b.le	0x100c0b5f4 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1f4>
100c0b5ec:     	add	w0, w0, #0x1
100c0b5f0:     	b	0x100c0b63c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x23c>
100c0b5f4:     	ldp	x1, x2, [x19]
100c0b5f8:     	stp	x1, x2, [sp, #0x8]
100c0b5fc:     	ldr	w1, [sp, #0x10]
100c0b600:     	sub	w2, w1, w0
100c0b604:     	mov	w3, w0
100c0b608:     	add	x3, x3, w2, uxtw
100c0b60c:     	cmp	x3, w1, uxtw
100c0b610:     	b.hi	0x100c0bd90 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x990>
100c0b614:     	ldr	x1, [sp, #0x8]
100c0b618:     	mov	w3, w0
100c0b61c:     	add	x1, x1, x3
100c0b620:     	cmp	w2, #0x8
100c0b624:     	b.lt	0x100c0bd98 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x998>
100c0b628:     	ldr	x1, [x1]
100c0b62c:     	eor	x1, x1, #0x2020202020202020
100c0b630:     	rbit	x1, x1
100c0b634:     	clz	x1, x1
100c0b638:     	add	w0, w0, w1, asr #3
100c0b63c:     	ldr	w1, [x19, #0x8]
100c0b640:     	cmp	w0, w1
100c0b644:     	b.ge	0x100c0b674 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x274>
100c0b648:     	ldr	w1, [x19, #0x8]
100c0b64c:     	cmp	w0, w1
100c0b650:     	b.hs	0x100c0bda4 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x9a4>
100c0b654:     	ldr	x2, [x19]
100c0b658:     	ldrb	w2, [x2, w0, uxtw #0]
100c0b65c:     	cmp	w2, #0x20
100c0b660:     	b.eq	0x100c0b5e0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1e0>
100c0b664:     	sub	w1, w2, #0x9
100c0b668:     	cmp	w1, #0x1
100c0b66c:     	ccmp	w2, #0xd, #0x4, hi
100c0b670:     	b.eq	0x100c0b5ec <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1ec>
100c0b674:     	str	w0, [x19, #0x1c]
100c0b678:     	ldr	x0, [x19]
100c0b67c:     	mov	x20, x0
100c0b680:     	ldr	w1, [x19, #0x1c]
100c0b684:     	ldr	w2, [x19, #0x8]
100c0b688:     	cmp	w1, w2
100c0b68c:     	b.hs	0x100c0b8ac <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x4ac>
100c0b690:     	ldrb	w2, [x20, w1, sxtw #0]
100c0b694:     	cmp	w2, #0x22
100c0b698:     	b.ne	0x100c0b8ac <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x4ac>
100c0b69c:     	add	w21, w1, #0x1
100c0b6a0:     	ldr	w1, [x19, #0x20]
100c0b6a4:     	sub	w1, w21, w1
100c0b6a8:     	add	w22, w1, #0x40
100c0b6ac:     	cmp	w22, #0x40
100c0b6b0:     	b.lo	0x100c0b81c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x41c>
100c0b6b4:     	ldr	w1, [x19, #0x8]
100c0b6b8:     	sub	w1, w1, #0x40
100c0b6bc:     	cmp	w21, w1
100c0b6c0:     	b.gt	0x100c0b81c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x41c>
100c0b6c4:     	mov	x1, x0
100c0b6c8:     	sxtw	x2, w21
100c0b6cc:     	ldr	q8, [x1, x2]
100c0b6d0:     	add	w2, w21, #0x10
100c0b6d4:     	sxtw	x2, w2
100c0b6d8:     	ldr	q9, [x1, x2]
100c0b6dc:     	add	w2, w21, #0x20
100c0b6e0:     	sxtw	x2, w2
100c0b6e4:     	ldr	q10, [x1, x2]
100c0b6e8:     	add	w2, w21, #0x30
100c0b6ec:     	sxtw	x2, w2
100c0b6f0:     	ldr	q11, [x1, x2]
100c0b6f4:     	orr.16b	v0, v8, v9
100c0b6f8:     	orr.16b	v1, v10, v11
100c0b6fc:     	orr.16b	v0, v0, v1
100c0b700:     	umaxv.16b	b0, v0
100c0b704:     	umov.b	w1, v0[0]
100c0b708:     	cmp	w1, #0x80
100c0b70c:     	b.lt	0x100c0b788 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x388>
100c0b710:     	ldr	x1, [x19, #0x8]
100c0b714:     	mov	w2, w21
100c0b718:     	mov.16b	v0, v8
100c0b71c:     	mov.16b	v1, v9
100c0b720:     	mov.16b	v2, v10
100c0b724:     	mov.16b	v3, v11
100c0b728:     	mov.d	v12[0], v8[1]
100c0b72c:     	mov.d	v13[0], v9[1]
100c0b730:     	mov.d	v14[0], v10[1]
100c0b734:     	mov.d	v15[0], v11[1]
100c0b738:     	bl	0x1001f07a0 <_JsonSkim_JsonSkim_ProjectionUtf8__IsValidStringBlock>
100c0b73c:     	mov.d	v8[1], v12[0]
100c0b740:     	mov.d	v9[1], v13[0]
100c0b744:     	mov.d	v10[1], v14[0]
100c0b748:     	mov.d	v11[1], v15[0]
100c0b74c:     	cbnz	w0, 0x100c0b788 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x388>
100c0b750:     	ldrb	w0, [x19, #0x14]
100c0b754:     	cbnz	w0, 0x100c0b780 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x380>
100c0b758:     	mov	x0, x19
100c0b75c:     	mov.d	v12[0], v8[1]
100c0b760:     	mov.d	v13[0], v9[1]
100c0b764:     	mov.d	v14[0], v10[1]
100c0b768:     	mov.d	v15[0], v11[1]
100c0b76c:     	bl	0x1001ed580 <_JsonSkim_JsonSkim_ProjectionReader__Fail>
100c0b770:     	mov.d	v8[1], v12[0]
100c0b774:     	mov.d	v9[1], v13[0]
100c0b778:     	mov.d	v10[1], v14[0]
100c0b77c:     	mov.d	v11[1], v15[0]
100c0b780:     	mov	w1, #0x1                ; =1
100c0b784:     	strb	w1, [x19, #0x15]
100c0b788:     	movi.16b	v16, #0x22
100c0b78c:     	cmeq.16b	v17, v8, v16
100c0b790:     	movi.16b	v18, #0x5c
100c0b794:     	cmeq.16b	v19, v8, v18
100c0b798:     	orr.16b	v17, v17, v19
100c0b79c:     	movi.16b	v19, #0x20
100c0b7a0:     	cmhi.16b	v20, v19, v8
100c0b7a4:     	orr.16b	v17, v17, v20
100c0b7a8:     	cmeq.16b	v20, v9, v16
100c0b7ac:     	cmeq.16b	v21, v9, v18
100c0b7b0:     	orr.16b	v20, v20, v21
100c0b7b4:     	cmhi.16b	v21, v19, v9
100c0b7b8:     	orr.16b	v20, v20, v21
100c0b7bc:     	cmeq.16b	v21, v10, v16
100c0b7c0:     	cmeq.16b	v22, v10, v18
100c0b7c4:     	orr.16b	v21, v21, v22
100c0b7c8:     	cmhi.16b	v22, v19, v10
100c0b7cc:     	orr.16b	v21, v21, v22
100c0b7d0:     	cmeq.16b	v16, v11, v16
100c0b7d4:     	cmeq.16b	v18, v11, v18
100c0b7d8:     	orr.16b	v16, v16, v18
100c0b7dc:     	cmhi.16b	v18, v19, v11
100c0b7e0:     	orr.16b	v16, v16, v18
100c0b7e4:     	ldr	q18, 0x100c0bdb0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x9b0>
100c0b7e8:     	and.16b	v17, v17, v18
100c0b7ec:     	and.16b	v19, v20, v18
100c0b7f0:     	addp.16b	v17, v17, v19
100c0b7f4:     	and.16b	v19, v21, v18
100c0b7f8:     	and.16b	v16, v16, v18
100c0b7fc:     	addp.16b	v16, v19, v16
100c0b800:     	addp.16b	v16, v17, v16
100c0b804:     	addp.16b	v16, v16, v16
100c0b808:     	mov.d	x1, v16[0]
100c0b80c:     	str	x1, [x19, #0x28]
100c0b810:     	add	w1, w21, #0x40
100c0b814:     	str	w1, [x19, #0x20]
100c0b818:     	mov	w22, wzr
100c0b81c:     	ldr	x1, [x19, #0x28]
100c0b820:     	lsr	x1, x1, x22
100c0b824:     	cmp	w22, #0x40
100c0b828:     	b.hs	0x100c0b8ac <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x4ac>
100c0b82c:     	cbz	x1, 0x100c0b8ac <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x4ac>
100c0b830:     	rbit	x1, x1
100c0b834:     	clz	x1, x1
100c0b838:     	add	w1, w21, w1
100c0b83c:     	ldr	x0, [x19]
100c0b840:     	ldrb	w0, [x0, w1, sxtw #0]
100c0b844:     	cmp	w0, #0x22
100c0b848:     	b.ne	0x100c0b8ac <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x4ac>
100c0b84c:     	ldr	w0, [x19, #0x8]
100c0b850:     	sub	w2, w0, #0x2
100c0b854:     	cmp	w1, w2
100c0b858:     	b.ge	0x100c0b8ac <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x4ac>
100c0b85c:     	add	w2, w1, #0x1
100c0b860:     	ldrb	w2, [x20, w2, sxtw #0]
100c0b864:     	cmp	w2, #0x3a
100c0b868:     	b.ne	0x100c0b8ac <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x4ac>
100c0b86c:     	add	w2, w1, #0x2
100c0b870:     	ldrb	w3, [x20, w2, sxtw #0]
100c0b874:     	cmp	w3, #0x20
100c0b878:     	b.ne	0x100c0b880 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x480>
100c0b87c:     	add	w2, w2, #0x1
100c0b880:     	cmp	w2, w0
100c0b884:     	b.hs	0x100c0b8ac <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x4ac>
100c0b888:     	ldrb	w0, [x20, w2, sxtw #0]
100c0b88c:     	cmp	w0, #0x20
100c0b890:     	b.le	0x100c0b8ac <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x4ac>
100c0b894:     	sub	w22, w1, w21
100c0b898:     	sxtw	x1, w21
100c0b89c:     	add	x20, x20, x1
100c0b8a0:     	str	w2, [x19, #0x1c]
100c0b8a4:     	str	wzr, [sp, #0x58]
100c0b8a8:     	b	0x100c0bae8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x6e8>
100c0b8ac:     	add	x1, sp, #0x58
100c0b8b0:     	mov	x0, x19
100c0b8b4:     	bl	0x1001f02a0 <_JsonSkim_JsonSkim_ProjectionReader__ReadRawString_0>
100c0b8b8:     	mov	x20, x0
100c0b8bc:     	mov	w22, w1
100c0b8c0:     	ldr	w0, [x19, #0x1c]
100c0b8c4:     	asr	w1, w0, #0
100c0b8c8:     	ldr	w2, [x19, #0x8]
100c0b8cc:     	sub	w3, w2, #0x2
100c0b8d0:     	cmp	w1, w3
100c0b8d4:     	b.ge	0x100c0b918 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x518>
100c0b8d8:     	cmp	w1, w2
100c0b8dc:     	b.hs	0x100c0bda4 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x9a4>
100c0b8e0:     	ldr	x3, [x19]
100c0b8e4:     	ldrb	w4, [x3, w1, uxtw #0]
100c0b8e8:     	cmp	w4, #0x3a
100c0b8ec:     	b.ne	0x100c0b918 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x518>
100c0b8f0:     	add	w21, w1, #0x1
100c0b8f4:     	ldrb	w4, [x3, w21, uxtw #0]
100c0b8f8:     	cmp	w4, #0x20
100c0b8fc:     	b.ne	0x100c0b910 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x510>
100c0b900:     	add	w23, w1, #0x2
100c0b904:     	ldrb	w3, [x3, w23, uxtw #0]
100c0b908:     	cmp	w3, #0x20
100c0b90c:     	b.gt	0x100c0bae4 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x6e4>
100c0b910:     	cmp	w4, #0x20
100c0b914:     	b.gt	0x100c0badc <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x6dc>
100c0b918:     	cmp	w0, w2
100c0b91c:     	b.hs	0x100c0b9dc <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x5dc>
100c0b920:     	cmp	w0, w2
100c0b924:     	b.hs	0x100c0bda4 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x9a4>
100c0b928:     	ldr	x3, [x19]
100c0b92c:     	ldrb	w1, [x3, w0, uxtw #0]
100c0b930:     	cmp	w1, #0x20
100c0b934:     	b.gt	0x100c0b9dc <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x5dc>
100c0b938:     	ldr	w1, [x19, #0x8]
100c0b93c:     	cmp	w0, w1
100c0b940:     	b.ge	0x100c0b9d8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x5d8>
100c0b944:     	b	0x100c0b9b4 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x5b4>
100c0b948:     	sub	w1, w2, #0x8
100c0b94c:     	cmp	w0, w1
100c0b950:     	b.le	0x100c0b95c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x55c>
100c0b954:     	add	w0, w0, #0x1
100c0b958:     	b	0x100c0b9a8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x5a8>
100c0b95c:     	ldp	x1, x4, [x19]
100c0b960:     	stp	x1, x4, [sp, #0x38]
100c0b964:     	ldr	w1, [sp, #0x40]
100c0b968:     	sub	w1, w1, w0
100c0b96c:     	mov	w4, w0
100c0b970:     	add	x4, x4, w1, uxtw
100c0b974:     	ldr	w5, [sp, #0x40]
100c0b978:     	cmp	x4, x5
100c0b97c:     	b.hi	0x100c0bd90 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x990>
100c0b980:     	ldr	x4, [sp, #0x38]
100c0b984:     	mov	w5, w0
100c0b988:     	add	x4, x4, x5
100c0b98c:     	cmp	w1, #0x8
100c0b990:     	b.lt	0x100c0bd98 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x998>
100c0b994:     	ldr	x1, [x4]
100c0b998:     	eor	x1, x1, #0x2020202020202020
100c0b99c:     	rbit	x1, x1
100c0b9a0:     	clz	x1, x1
100c0b9a4:     	add	w0, w0, w1, asr #3
100c0b9a8:     	ldr	w1, [x19, #0x8]
100c0b9ac:     	cmp	w0, w1
100c0b9b0:     	b.ge	0x100c0b9d8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x5d8>
100c0b9b4:     	cmp	w0, w2
100c0b9b8:     	b.hs	0x100c0bda4 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x9a4>
100c0b9bc:     	ldrb	w1, [x3, w0, uxtw #0]
100c0b9c0:     	cmp	w1, #0x20
100c0b9c4:     	b.eq	0x100c0b948 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x548>
100c0b9c8:     	sub	w4, w1, #0x9
100c0b9cc:     	cmp	w4, #0x1
100c0b9d0:     	ccmp	w1, #0xd, #0x4, hi
100c0b9d4:     	b.eq	0x100c0b954 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x554>
100c0b9d8:     	str	w0, [x19, #0x1c]
100c0b9dc:     	ldr	w0, [x19, #0x1c]
100c0b9e0:     	ldr	w1, [x19, #0x8]
100c0b9e4:     	cmp	w0, w1
100c0b9e8:     	b.hs	0x100c0ba0c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x60c>
100c0b9ec:     	asr	w1, w0, #0
100c0b9f0:     	ldr	x2, [x19]
100c0b9f4:     	ldrb	w1, [x2, w1, uxtw #0]
100c0b9f8:     	cmp	w1, #0x3a
100c0b9fc:     	b.ne	0x100c0ba0c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x60c>
100c0ba00:     	add	w0, w0, #0x1
100c0ba04:     	str	w0, [x19, #0x1c]
100c0ba08:     	b	0x100c0ba14 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x614>
100c0ba0c:     	mov	x0, x19
100c0ba10:     	bl	0x1001ed580 <_JsonSkim_JsonSkim_ProjectionReader__Fail>
100c0ba14:     	ldr	w0, [x19, #0x1c]
100c0ba18:     	ldr	w1, [x19, #0x8]
100c0ba1c:     	cmp	w0, w1
100c0ba20:     	b.hs	0x100c0bae8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x6e8>
100c0ba24:     	ldr	x2, [x19]
100c0ba28:     	ldrb	w3, [x2, w0, uxtw #0]
100c0ba2c:     	cmp	w3, #0x20
100c0ba30:     	b.gt	0x100c0bae8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x6e8>
100c0ba34:     	ldr	w3, [x19, #0x8]
100c0ba38:     	cmp	w0, w3
100c0ba3c:     	b.ge	0x100c0bad4 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x6d4>
100c0ba40:     	b	0x100c0bab0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x6b0>
100c0ba44:     	sub	w3, w1, #0x8
100c0ba48:     	cmp	w0, w3
100c0ba4c:     	b.le	0x100c0ba58 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x658>
100c0ba50:     	add	w0, w0, #0x1
100c0ba54:     	b	0x100c0baa4 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x6a4>
100c0ba58:     	ldp	x3, x4, [x19]
100c0ba5c:     	stp	x3, x4, [sp, #0x28]
100c0ba60:     	ldr	w3, [sp, #0x30]
100c0ba64:     	sub	w3, w3, w0
100c0ba68:     	mov	w4, w0
100c0ba6c:     	add	x4, x4, w3, uxtw
100c0ba70:     	ldr	w5, [sp, #0x30]
100c0ba74:     	cmp	x4, x5
100c0ba78:     	b.hi	0x100c0bd90 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x990>
100c0ba7c:     	ldr	x4, [sp, #0x28]
100c0ba80:     	mov	w5, w0
100c0ba84:     	add	x4, x4, x5
100c0ba88:     	cmp	w3, #0x8
100c0ba8c:     	b.lt	0x100c0bd98 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x998>
100c0ba90:     	ldr	x3, [x4]
100c0ba94:     	eor	x3, x3, #0x2020202020202020
100c0ba98:     	rbit	x3, x3
100c0ba9c:     	clz	x3, x3
100c0baa0:     	add	w0, w0, w3, asr #3
100c0baa4:     	ldr	w3, [x19, #0x8]
100c0baa8:     	cmp	w0, w3
100c0baac:     	b.ge	0x100c0bad4 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x6d4>
100c0bab0:     	cmp	w0, w1
100c0bab4:     	b.hs	0x100c0bda4 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x9a4>
100c0bab8:     	ldrb	w3, [x2, w0, uxtw #0]
100c0babc:     	cmp	w3, #0x20
100c0bac0:     	b.eq	0x100c0ba44 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x644>
100c0bac4:     	sub	w4, w3, #0x9
100c0bac8:     	cmp	w4, #0x1
100c0bacc:     	ccmp	w3, #0xd, #0x4, hi
100c0bad0:     	b.eq	0x100c0ba50 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x650>
100c0bad4:     	str	w0, [x19, #0x1c]
100c0bad8:     	b	0x100c0bae8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x6e8>
100c0badc:     	str	w21, [x19, #0x1c]
100c0bae0:     	b	0x100c0bae8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x6e8>
100c0bae4:     	str	w23, [x19, #0x1c]
100c0bae8:     	ldrb	w0, [sp, #0x58]
100c0baec:     	cbz	w0, 0x100c0bb0c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x70c>
100c0baf0:     	mov	x0, x20
100c0baf4:     	mov	w1, w22
100c0baf8:     	adrp	x2, 0x101c2e000 <___utf8str_PssCaptureSnapshot+0xd>
100c0bafc:     	add	x2, x2, #0xb20
100c0bb00:     	mov	w3, #0x7                ; =7
100c0bb04:     	bl	0x1001eda80 <_JsonSkim_JsonSkim_ProjectionReader__NameEquals>
100c0bb08:     	b	0x100c0bb44 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x744>
100c0bb0c:     	cmp	w22, #0x7
100c0bb10:     	b.eq	0x100c0bb1c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x71c>
100c0bb14:     	mov	w0, wzr
100c0bb18:     	b	0x100c0bb44 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x744>
100c0bb1c:     	mov	x0, x20
100c0bb20:     	adrp	x1, 0x101c2e000 <___utf8str_PssCaptureSnapshot+0xd>
100c0bb24:     	add	x1, x1, #0xb20
100c0bb28:     	ldr	w2, [x0]
100c0bb2c:     	ldur	w0, [x0, #0x3]
100c0bb30:     	ldr	w3, [x1]
100c0bb34:     	ldur	w1, [x1, #0x3]
100c0bb38:     	cmp	w2, w3
100c0bb3c:     	ccmp	w0, w1, #0x0, eq
100c0bb40:     	cset	x0, eq
100c0bb44:     	cbnz	w0, 0x100c0bbd8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x7d8>
100c0bb48:     	ldrb	w0, [sp, #0x58]
100c0bb4c:     	cbz	w0, 0x100c0bb6c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x76c>
100c0bb50:     	mov	x0, x20
100c0bb54:     	mov	w1, w22
100c0bb58:     	adrp	x2, 0x101c2e000 <___utf8str_PssCaptureSnapshot+0xd>
100c0bb5c:     	add	x2, x2, #0xb50
100c0bb60:     	mov	w3, #0xc                ; =12
100c0bb64:     	bl	0x1001eda80 <_JsonSkim_JsonSkim_ProjectionReader__NameEquals>
100c0bb68:     	b	0x100c0bba0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x7a0>
100c0bb6c:     	cmp	w22, #0xc
100c0bb70:     	b.eq	0x100c0bb7c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x77c>
100c0bb74:     	mov	w0, wzr
100c0bb78:     	b	0x100c0bba0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x7a0>
100c0bb7c:     	adrp	x0, 0x101c2e000 <___utf8str_PssCaptureSnapshot+0xd>
100c0bb80:     	add	x0, x0, #0xb50
100c0bb84:     	ldr	x1, [x20]
100c0bb88:     	ldur	x2, [x20, #0x4]
100c0bb8c:     	ldr	x3, [x0]
100c0bb90:     	ldur	x0, [x0, #0x4]
100c0bb94:     	cmp	x1, x3
100c0bb98:     	ccmp	x2, x0, #0x0, eq
100c0bb9c:     	cset	x0, eq
100c0bba0:     	cbnz	w0, 0x100c0bbb0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x7b0>
100c0bba4:     	mov	x0, x19
100c0bba8:     	bl	0x1001ee460 <_JsonSkim_JsonSkim_ProjectionReader__SkipValue>
100c0bbac:     	b	0x100c0bbfc <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x7fc>
100c0bbb0:     	mov	x0, x19
100c0bbb4:     	bl	0x1001ed6e0 <_JsonSkim_JsonSkim_ProjectionReader__TryReadNull>
100c0bbb8:     	cbz	w0, 0x100c0bbc4 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x7c4>
100c0bbbc:     	mov	x20, xzr
100c0bbc0:     	b	0x100c0bbd0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x7d0>
100c0bbc4:     	mov	x0, x19
100c0bbc8:     	bl	0x1001edce0 <_JsonSkim_JsonSkim_ProjectionReader__ReadString>
100c0bbcc:     	mov	x20, x0
100c0bbd0:     	str	x20, [sp, #0x68]
100c0bbd4:     	b	0x100c0bbfc <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x7fc>
100c0bbd8:     	mov	x0, x19
100c0bbdc:     	bl	0x1001ed6e0 <_JsonSkim_JsonSkim_ProjectionReader__TryReadNull>
100c0bbe0:     	cbz	w0, 0x100c0bbec <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x7ec>
100c0bbe4:     	mov	x20, xzr
100c0bbe8:     	b	0x100c0bbf8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x7f8>
100c0bbec:     	mov	x0, x19
100c0bbf0:     	bl	0x1001edce0 <_JsonSkim_JsonSkim_ProjectionReader__ReadString>
100c0bbf4:     	mov	x20, x0
100c0bbf8:     	str	x20, [sp, #0x60]
100c0bbfc:     	ldr	w0, [x19, #0x1c]
100c0bc00:     	ldr	w1, [x19, #0x8]
100c0bc04:     	cmp	w0, w1
100c0bc08:     	b.hs	0x100c0bcc8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x8c8>
100c0bc0c:     	cmp	w0, w1
100c0bc10:     	b.hs	0x100c0bda4 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x9a4>
100c0bc14:     	ldr	x2, [x19]
100c0bc18:     	ldrb	w3, [x2, w0, uxtw #0]
100c0bc1c:     	cmp	w3, #0x20
100c0bc20:     	b.gt	0x100c0bcc8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x8c8>
100c0bc24:     	ldr	w3, [x19, #0x8]
100c0bc28:     	cmp	w0, w3
100c0bc2c:     	b.ge	0x100c0bcc4 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x8c4>
100c0bc30:     	b	0x100c0bca0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x8a0>
100c0bc34:     	sub	w3, w1, #0x8
100c0bc38:     	cmp	w0, w3
100c0bc3c:     	b.le	0x100c0bc48 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x848>
100c0bc40:     	add	w0, w0, #0x1
100c0bc44:     	b	0x100c0bc94 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x894>
100c0bc48:     	ldp	x3, x4, [x19]
100c0bc4c:     	stp	x3, x4, [sp, #0x18]
100c0bc50:     	ldr	w3, [sp, #0x20]
100c0bc54:     	sub	w3, w3, w0
100c0bc58:     	mov	w4, w0
100c0bc5c:     	add	x4, x4, w3, uxtw
100c0bc60:     	ldr	w5, [sp, #0x20]
100c0bc64:     	cmp	x4, x5
100c0bc68:     	b.hi	0x100c0bd90 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x990>
100c0bc6c:     	ldr	x4, [sp, #0x18]
100c0bc70:     	mov	w5, w0
100c0bc74:     	add	x4, x4, x5
100c0bc78:     	cmp	w3, #0x8
100c0bc7c:     	b.lt	0x100c0bd98 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x998>
100c0bc80:     	ldr	x3, [x4]
100c0bc84:     	eor	x3, x3, #0x2020202020202020
100c0bc88:     	rbit	x3, x3
100c0bc8c:     	clz	x3, x3
100c0bc90:     	add	w0, w0, w3, asr #3
100c0bc94:     	ldr	w3, [x19, #0x8]
100c0bc98:     	cmp	w0, w3
100c0bc9c:     	b.ge	0x100c0bcc4 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x8c4>
100c0bca0:     	cmp	w0, w1
100c0bca4:     	b.hs	0x100c0bda4 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x9a4>
100c0bca8:     	ldrb	w3, [x2, w0, uxtw #0]
100c0bcac:     	cmp	w3, #0x20
100c0bcb0:     	b.eq	0x100c0bc34 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x834>
100c0bcb4:     	sub	w4, w3, #0x9
100c0bcb8:     	cmp	w4, #0x1
100c0bcbc:     	ccmp	w3, #0xd, #0x4, hi
100c0bcc0:     	b.eq	0x100c0bc40 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x840>
100c0bcc4:     	str	w0, [x19, #0x1c]
100c0bcc8:     	ldr	w0, [x19, #0x1c]
100c0bccc:     	ldr	w1, [x19, #0x8]
100c0bcd0:     	cmp	w0, w1
100c0bcd4:     	b.lo	0x100c0bce0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x8e0>
100c0bcd8:     	mov	x0, x19
100c0bcdc:     	bl	0x1001ed580 <_JsonSkim_JsonSkim_ProjectionReader__Fail>
100c0bce0:     	ldr	w0, [x19, #0x1c]
100c0bce4:     	add	w1, w0, #0x1
100c0bce8:     	str	w1, [x19, #0x1c]
100c0bcec:     	ldr	w1, [x19, #0x8]
100c0bcf0:     	cmp	w0, w1
100c0bcf4:     	b.hs	0x100c0bda4 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x9a4>
100c0bcf8:     	ldr	x1, [x19]
100c0bcfc:     	ldrb	w0, [x1, w0, uxtw #0]
100c0bd00:     	cmp	w0, #0x2c
100c0bd04:     	b.ne	0x100c0bd48 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x948>
100c0bd08:     	stp	xzr, xzr, [sp, #0x8]
100c0bd0c:     	ldr	w0, [x19, #0x1c]
100c0bd10:     	ldr	w1, [x19, #0x8]
100c0bd14:     	cmp	w0, w1
100c0bd18:     	b.hs	0x100c0b678 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x278>
100c0bd1c:     	ldr	w1, [x19, #0x8]
100c0bd20:     	cmp	w0, w1
100c0bd24:     	b.hs	0x100c0bda4 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x9a4>
100c0bd28:     	ldr	x1, [x19]
100c0bd2c:     	ldrb	w1, [x1, w0, uxtw #0]
100c0bd30:     	cmp	w1, #0x20
100c0bd34:     	b.gt	0x100c0b678 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x278>
100c0bd38:     	ldr	w1, [x19, #0x8]
100c0bd3c:     	cmp	w0, w1
100c0bd40:     	b.ge	0x100c0b674 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x274>
100c0bd44:     	b	0x100c0b648 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x248>
100c0bd48:     	cmp	w0, #0x7d
100c0bd4c:     	b.eq	0x100c0bd58 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x958>
100c0bd50:     	mov	x0, x19
100c0bd54:     	bl	0x1001ed580 <_JsonSkim_JsonSkim_ProjectionReader__Fail>
100c0bd58:     	ldr	w0, [x19, #0x18]
100c0bd5c:     	sub	w0, w0, #0x1
100c0bd60:     	str	w0, [x19, #0x18]
100c0bd64:     	b	0x100c0b5b4 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1b4>
100c0bd68:     	adrp	x0, 0x102b33000 <__ZTV102Boxed_System_Security_Cryptography_System_Security_Cryptography_X509Certificates_Asn1_KeyUsageFlagsAsn>
100c0bd6c:     	add	x0, x0, #0xd08
100c0bd70:     	bl	0x100096914 <_RhpNewFast>
100c0bd74:     	mov	x19, x0
100c0bd78:     	adrp	x1, 0x10277f000 <___Str_InlineArrayFirstElementRef+0x30>
100c0bd7c:     	add	x1, x1, #0x858
100c0bd80:     	bl	0x101020dd0 <_System_Text_Json_System_Text_Json_JsonException___ctor_2>
100c0bd84:     	mov	x0, x19
100c0bd88:     	bl	0x100096c64 <_RhpThrowEx>
100c0bd8c:     	brk	#0xf000
100c0bd90:     	bl	0x100db7ba0 <_S_P_CoreLib_System_ThrowHelper__ThrowArgumentOutOfRangeException>
100c0bd94:     	brk	#0xf000
100c0bd98:     	mov	w0, #0x28               ; =40
100c0bd9c:     	bl	0x100db8120 <_S_P_CoreLib_System_ThrowHelper__ThrowArgumentOutOfRangeException_0>
100c0bda0:     	brk	#0xf000
100c0bda4:     	bl	0x100e8c600 <_S_P_CoreLib_Internal_Runtime_CompilerHelpers_ThrowHelpers__ThrowIndexOutOfRangeException>
100c0bda8:     	brk	#0xf000
100c0bdac:     	udf	#0x0
100c0bdb0:     	stxrb	w4, w1, [x16]
100c0bdb4:     	<unknown>
100c0bdb8:     	stxrb	w4, w1, [x16]
100c0bdbc:     	<unknown>
