; PluginVersion reader in the actual macOS ARM64 BenchmarkDotNet executable, .NET 10.0.3.
0000000100c0d280 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6>:
100c0d280:     	stp	d11, d10, [sp, #-0x70]!
100c0d284:     	stp	d9, d8, [sp, #0x10]
100c0d288:     	stp	x26, x25, [sp, #0x20]
100c0d28c:     	stp	x24, x23, [sp, #0x30]
100c0d290:     	stp	x22, x21, [sp, #0x40]
100c0d294:     	stp	x20, x19, [sp, #0x50]
100c0d298:     	stp	x29, x30, [sp, #0x60]
100c0d29c:     	add	x29, sp, #0x60
100c0d2a0:     	sub	sp, sp, #0x400
100c0d2a4:     	movi.16b	v16, #0x0
100c0d2a8:     	sub	x9, x29, #0x478
100c0d2ac:     	mov	x10, #0x3b8             ; =952
100c0d2b0:     	stp	q16, q16, [x9, #0x20]
100c0d2b4:     	stp	q16, q16, [x9, #0x40]!
100c0d2b8:     	subs	x10, x10, #0x40
100c0d2bc:     	b.ge	0x100c0d2b0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x30>
100c0d2c0:     	stp	q16, q16, [x9, #0x20]
100c0d2c4:     	stp	xzr, xzr, [x9, #0x40]
100c0d2c8:     	str	xzr, [x9, #0x50]
100c0d2cc:     	mov	x19, x0
100c0d2d0:     	ldr	w0, [x19, #0x18]
100c0d2d4:     	ldr	w1, [x19, #0x10]
100c0d2d8:     	cmp	w0, w1
100c0d2dc:     	b.ge	0x100c0d3b0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x130>
100c0d2e0:     	ldr	w0, [x19, #0x1c]
100c0d2e4:     	ldr	w1, [x19, #0x8]
100c0d2e8:     	cmp	w0, w1
100c0d2ec:     	b.hs	0x100c0d3b0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x130>
100c0d2f0:     	asr	w1, w0, #0
100c0d2f4:     	ldr	x2, [x19]
100c0d2f8:     	ldrb	w1, [x2, w1, uxtw #0]
100c0d2fc:     	cmp	w1, #0x7b
100c0d300:     	b.ne	0x100c0d3b0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x130>
100c0d304:     	add	w0, w0, #0x1
100c0d308:     	str	w0, [x19, #0x1c]
100c0d30c:     	ldr	w0, [x19, #0x18]
100c0d310:     	cmp	w0, #0x40
100c0d314:     	b.ge	0x100c0e3b8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1138>
100c0d318:     	ldr	w0, [x19, #0x18]
100c0d31c:     	add	w0, w0, #0x1
100c0d320:     	str	w0, [x19, #0x18]
100c0d324:     	add	x0, sp, #0x3f0
100c0d328:     	stp	xzr, xzr, [x0]
100c0d32c:     	ldr	w0, [x19, #0x1c]
100c0d330:     	ldr	w1, [x19, #0x8]
100c0d334:     	cmp	w0, w1
100c0d338:     	b.hs	0x100c0d34c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xcc>
100c0d33c:     	ldr	x2, [x19]
100c0d340:     	ldrb	w2, [x2, w0, uxtw #0]
100c0d344:     	cmp	w2, #0x20
100c0d348:     	b.le	0x100c0e460 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x11e0>
100c0d34c:     	ldr	w0, [x19, #0x1c]
100c0d350:     	ldr	w1, [x19, #0x8]
100c0d354:     	cmp	w0, w1
100c0d358:     	b.hs	0x100c0d460 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1e0>
100c0d35c:     	asr	w1, w0, #0
100c0d360:     	ldr	x2, [x19]
100c0d364:     	ldrb	w1, [x2, w1, uxtw #0]
100c0d368:     	cmp	w1, #0x7d
100c0d36c:     	b.ne	0x100c0d460 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1e0>
100c0d370:     	add	w0, w0, #0x1
100c0d374:     	str	w0, [x19, #0x1c]
100c0d378:     	ldr	w0, [x19, #0x18]
100c0d37c:     	sub	w0, w0, #0x1
100c0d380:     	str	w0, [x19, #0x18]
100c0d384:     	ldr	x0, [sp, #0x3f0]
100c0d388:     	ldr	x1, [sp, #0x3f8]
100c0d38c:     	sub	sp, x29, #0x60
100c0d390:     	ldp	x29, x30, [sp, #0x60]
100c0d394:     	ldp	x20, x19, [sp, #0x50]
100c0d398:     	ldp	x22, x21, [sp, #0x40]
100c0d39c:     	ldp	x24, x23, [sp, #0x30]
100c0d3a0:     	ldp	x26, x25, [sp, #0x20]
100c0d3a4:     	ldp	d9, d8, [sp, #0x10]
100c0d3a8:     	ldp	d11, d10, [sp], #0x70
100c0d3ac:     	ret
100c0d3b0:     	mov	x0, x19
100c0d3b4:     	bl	0x1001ed5e0 <_JsonSkim_JsonSkim_ProjectionReader__Fail>
100c0d3b8:     	b	0x100c0d30c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x8c>
100c0d3bc:     	strb	wzr, [sp, #0x28]
100c0d3c0:     	add	x1, sp, #0x28
100c0d3c4:     	mov	x0, x19
100c0d3c8:     	bl	0x1001f0860 <_JsonSkim_JsonSkim_ProjectionReader__ReadRawString_0>
100c0d3cc:     	ldr	w0, [x19, #0x1c]
100c0d3d0:     	ldr	w1, [x19, #0x8]
100c0d3d4:     	cmp	w0, w1
100c0d3d8:     	b.hs	0x100c0d3f8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x178>
100c0d3dc:     	ldr	w1, [x19, #0x8]
100c0d3e0:     	cmp	w0, w1
100c0d3e4:     	b.hs	0x100c0ecd8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a58>
100c0d3e8:     	ldr	x1, [x19]
100c0d3ec:     	ldrb	w1, [x1, w0, uxtw #0]
100c0d3f0:     	cmp	w1, #0x20
100c0d3f4:     	b.le	0x100c0eb58 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x18d8>
100c0d3f8:     	ldr	w0, [x19, #0x1c]
100c0d3fc:     	ldr	w1, [x19, #0x8]
100c0d400:     	cmp	w0, w1
100c0d404:     	b.hs	0x100c0eb98 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1918>
100c0d408:     	ldr	w0, [x19, #0x1c]
100c0d40c:     	add	w1, w0, #0x1
100c0d410:     	str	w1, [x19, #0x1c]
100c0d414:     	ldr	w1, [x19, #0x8]
100c0d418:     	cmp	w0, w1
100c0d41c:     	b.hs	0x100c0ecd8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a58>
100c0d420:     	ldr	x1, [x19]
100c0d424:     	ldrb	w20, [x1, w0, uxtw #0]
100c0d428:     	cmp	w20, #0x2c
100c0d42c:     	b.ne	0x100c0e3a0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1120>
100c0d430:     	stp	xzr, xzr, [sp, #0x8]
100c0d434:     	ldr	w0, [x19, #0x1c]
100c0d438:     	ldr	w1, [x19, #0x8]
100c0d43c:     	cmp	w0, w1
100c0d440:     	b.hs	0x100c0d460 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1e0>
100c0d444:     	ldr	w1, [x19, #0x8]
100c0d448:     	cmp	w0, w1
100c0d44c:     	b.hs	0x100c0ecd8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a58>
100c0d450:     	ldr	x1, [x19]
100c0d454:     	ldrb	w1, [x1, w0, uxtw #0]
100c0d458:     	cmp	w1, #0x20
100c0d45c:     	b.le	0x100c0ec20 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x19a0>
100c0d460:     	ldr	x20, [x19]
100c0d464:     	ldr	w0, [x19, #0x1c]
100c0d468:     	ldr	w1, [x19, #0x8]
100c0d46c:     	cmp	w0, w1
100c0d470:     	b.hs	0x100c0d750 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x4d0>
100c0d474:     	ldrb	w1, [x20, w0, sxtw #0]
100c0d478:     	cmp	w1, #0x22
100c0d47c:     	b.ne	0x100c0d750 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x4d0>
100c0d480:     	add	w21, w0, #0x1
100c0d484:     	ldr	w0, [x19, #0x20]
100c0d488:     	sub	w0, w21, w0
100c0d48c:     	add	w22, w0, #0x40
100c0d490:     	cmp	w22, #0x40
100c0d494:     	b.hs	0x100c0d610 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x390>
100c0d498:     	ldr	x0, [x19, #0x28]
100c0d49c:     	lsr	x0, x0, x22
100c0d4a0:     	cmp	w22, #0x40
100c0d4a4:     	b.hs	0x100c0d750 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x4d0>
100c0d4a8:     	cbz	x0, 0x100c0d750 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x4d0>
100c0d4ac:     	rbit	x0, x0
100c0d4b0:     	clz	x0, x0
100c0d4b4:     	add	w0, w21, w0
100c0d4b8:     	ldr	x1, [x19]
100c0d4bc:     	ldrb	w1, [x1, w0, sxtw #0]
100c0d4c0:     	cmp	w1, #0x22
100c0d4c4:     	b.ne	0x100c0d750 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x4d0>
100c0d4c8:     	ldr	w1, [x19, #0x8]
100c0d4cc:     	sub	w2, w1, #0x2
100c0d4d0:     	cmp	w0, w2
100c0d4d4:     	b.ge	0x100c0d750 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x4d0>
100c0d4d8:     	add	w2, w0, #0x1
100c0d4dc:     	ldrb	w2, [x20, w2, sxtw #0]
100c0d4e0:     	cmp	w2, #0x3a
100c0d4e4:     	b.ne	0x100c0d750 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x4d0>
100c0d4e8:     	add	w2, w0, #0x2
100c0d4ec:     	ldrb	w3, [x20, w2, sxtw #0]
100c0d4f0:     	cmp	w3, #0x20
100c0d4f4:     	b.eq	0x100c0e49c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x121c>
100c0d4f8:     	cmp	w2, w1
100c0d4fc:     	b.hs	0x100c0d750 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x4d0>
100c0d500:     	ldrb	w1, [x20, w2, sxtw #0]
100c0d504:     	cmp	w1, #0x20
100c0d508:     	b.le	0x100c0d750 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x4d0>
100c0d50c:     	sub	w22, w0, w21
100c0d510:     	sxtw	x0, w21
100c0d514:     	add	x20, x20, x0
100c0d518:     	str	w2, [x19, #0x1c]
100c0d51c:     	mov	w21, wzr
100c0d520:     	cbnz	w21, 0x100c0e6c8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1448>
100c0d524:     	cmp	w22, #0x7
100c0d528:     	b.eq	0x100c0da08 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x788>
100c0d52c:     	mov	w23, wzr
100c0d530:     	cbnz	w23, 0x100c0e008 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xd88>
100c0d534:     	cbnz	w21, 0x100c0e81c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x159c>
100c0d538:     	cmp	w22, #0xc
100c0d53c:     	b.eq	0x100c0da34 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x7b4>
100c0d540:     	mov	w21, wzr
100c0d544:     	cbnz	w21, 0x100c0dc98 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xa18>
100c0d548:     	ldr	w0, [x19, #0x1c]
100c0d54c:     	ldr	w1, [x19, #0x8]
100c0d550:     	cmp	w0, w1
100c0d554:     	b.hs	0x100c0d570 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x2f0>
100c0d558:     	cmp	w0, w1
100c0d55c:     	b.hs	0x100c0ecd8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a58>
100c0d560:     	ldr	x2, [x19]
100c0d564:     	ldrb	w2, [x2, w0, uxtw #0]
100c0d568:     	cmp	w2, #0x20
100c0d56c:     	b.le	0x100c0ea10 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1790>
100c0d570:     	ldr	w0, [x19, #0x1c]
100c0d574:     	ldr	w1, [x19, #0x8]
100c0d578:     	cmp	w0, w1
100c0d57c:     	b.hs	0x100c0ea4c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x17cc>
100c0d580:     	ldr	w0, [x19, #0x1c]
100c0d584:     	ldr	w1, [x19, #0x8]
100c0d588:     	cmp	w0, w1
100c0d58c:     	b.hs	0x100c0ecd8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a58>
100c0d590:     	ldr	x1, [x19]
100c0d594:     	ldrb	w20, [x1, w0, uxtw #0]
100c0d598:     	mov	w0, #0x7b               ; =123
100c0d59c:     	cmp	w20, #0x5b
100c0d5a0:     	ccmp	w20, w0, #0x4, ne
100c0d5a4:     	b.eq	0x100c0ea58 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x17d8>
100c0d5a8:     	cmp	w20, #0x30
100c0d5ac:     	b.ge	0x100c0db9c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x91c>
100c0d5b0:     	cmp	w20, #0x22
100c0d5b4:     	b.ne	0x100c0ea64 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x17e4>
100c0d5b8:     	ldr	w0, [x19, #0x1c]
100c0d5bc:     	add	w20, w0, #0x1
100c0d5c0:     	ldr	w0, [x19, #0x20]
100c0d5c4:     	sub	w0, w20, w0
100c0d5c8:     	add	w21, w0, #0x40
100c0d5cc:     	cmp	w21, #0x40
100c0d5d0:     	b.hs	0x100c0da5c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x7dc>
100c0d5d4:     	ldr	x1, [x19, #0x28]
100c0d5d8:     	lsr	x1, x1, x21
100c0d5dc:     	cmp	w21, #0x40
100c0d5e0:     	b.hs	0x100c0d3bc <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x13c>
100c0d5e4:     	cbz	x1, 0x100c0d3bc <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x13c>
100c0d5e8:     	rbit	x1, x1
100c0d5ec:     	clz	x1, x1
100c0d5f0:     	add	w1, w20, w1
100c0d5f4:     	ldr	x0, [x19]
100c0d5f8:     	ldrb	w0, [x0, w1, sxtw #0]
100c0d5fc:     	cmp	w0, #0x22
100c0d600:     	b.ne	0x100c0d3bc <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x13c>
100c0d604:     	add	w1, w1, #0x1
100c0d608:     	str	w1, [x19, #0x1c]
100c0d60c:     	b	0x100c0d3cc <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x14c>
100c0d610:     	ldr	w0, [x19, #0x8]
100c0d614:     	sub	w0, w0, #0x40
100c0d618:     	cmp	w21, w0
100c0d61c:     	b.gt	0x100c0d498 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x218>
100c0d620:     	ldr	x0, [x19]
100c0d624:     	sxtw	x1, w21
100c0d628:     	ldr	q0, [x0, x1]
100c0d62c:     	str	q0, [sp, #0x3d0]
100c0d630:     	add	w1, w21, #0x10
100c0d634:     	sxtw	x1, w1
100c0d638:     	ldr	q1, [x0, x1]
100c0d63c:     	str	q1, [sp, #0x3c0]
100c0d640:     	add	w1, w21, #0x20
100c0d644:     	sxtw	x1, w1
100c0d648:     	ldr	q2, [x0, x1]
100c0d64c:     	str	q2, [sp, #0x3b0]
100c0d650:     	add	w1, w21, #0x30
100c0d654:     	sxtw	x1, w1
100c0d658:     	ldr	q3, [x0, x1]
100c0d65c:     	str	q3, [sp, #0x3a0]
100c0d660:     	orr.16b	v16, v0, v1
100c0d664:     	orr.16b	v17, v2, v3
100c0d668:     	orr.16b	v16, v16, v17
100c0d66c:     	umaxv.16b	b16, v16
100c0d670:     	umov.b	w0, v16[0]
100c0d674:     	cmp	w0, #0x80
100c0d678:     	b.lt	0x100c0d6ac <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x42c>
100c0d67c:     	ldp	x0, x1, [x19]
100c0d680:     	mov	w2, w21
100c0d684:     	bl	0x1001f0d00 <_JsonSkim_JsonSkim_ProjectionUtf8__IsValidStringBlock>
100c0d688:     	cbnz	w0, 0x100c0d744 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x4c4>
100c0d68c:     	ldrb	w0, [x19, #0x14]
100c0d690:     	cbnz	w0, 0x100c0d69c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x41c>
100c0d694:     	mov	x0, x19
100c0d698:     	bl	0x1001ed5e0 <_JsonSkim_JsonSkim_ProjectionReader__Fail>
100c0d69c:     	mov	w0, #0x1                ; =1
100c0d6a0:     	strb	w0, [x19, #0x15]
100c0d6a4:     	ldp	q1, q0, [sp, #0x3c0]
100c0d6a8:     	ldp	q3, q2, [sp, #0x3a0]
100c0d6ac:     	movi.16b	v8, #0x22
100c0d6b0:     	cmeq.16b	v16, v0, v8
100c0d6b4:     	movi.16b	v9, #0x5c
100c0d6b8:     	cmeq.16b	v17, v0, v9
100c0d6bc:     	orr.16b	v16, v16, v17
100c0d6c0:     	movi.16b	v10, #0x20
100c0d6c4:     	cmhi.16b	v17, v10, v0
100c0d6c8:     	orr.16b	v16, v16, v17
100c0d6cc:     	cmeq.16b	v17, v1, v8
100c0d6d0:     	cmeq.16b	v18, v1, v9
100c0d6d4:     	orr.16b	v17, v17, v18
100c0d6d8:     	cmhi.16b	v18, v10, v1
100c0d6dc:     	orr.16b	v17, v17, v18
100c0d6e0:     	cmeq.16b	v18, v2, v8
100c0d6e4:     	cmeq.16b	v19, v2, v9
100c0d6e8:     	orr.16b	v18, v18, v19
100c0d6ec:     	cmhi.16b	v19, v10, v2
100c0d6f0:     	orr.16b	v18, v18, v19
100c0d6f4:     	cmeq.16b	v19, v3, v8
100c0d6f8:     	cmeq.16b	v20, v3, v9
100c0d6fc:     	orr.16b	v19, v19, v20
100c0d700:     	cmhi.16b	v20, v10, v3
100c0d704:     	orr.16b	v19, v19, v20
100c0d708:     	ldr	q20, 0x100c0ece0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a60>
100c0d70c:     	and.16b	v16, v16, v20
100c0d710:     	and.16b	v17, v17, v20
100c0d714:     	addp.16b	v16, v16, v17
100c0d718:     	and.16b	v17, v18, v20
100c0d71c:     	and.16b	v18, v19, v20
100c0d720:     	addp.16b	v17, v17, v18
100c0d724:     	addp.16b	v16, v16, v17
100c0d728:     	addp.16b	v16, v16, v16
100c0d72c:     	mov.d	x0, v16[0]
100c0d730:     	str	x0, [x19, #0x28]
100c0d734:     	add	w0, w21, #0x40
100c0d738:     	str	w0, [x19, #0x20]
100c0d73c:     	mov	w22, wzr
100c0d740:     	b	0x100c0d498 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x218>
100c0d744:     	ldp	q1, q0, [sp, #0x3c0]
100c0d748:     	ldp	q3, q2, [sp, #0x3a0]
100c0d74c:     	b	0x100c0d6ac <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x42c>
100c0d750:     	str	wzr, [sp, #0x398]
100c0d754:     	str	wzr, [sp, #0x390]
100c0d758:     	mov	w21, wzr
100c0d75c:     	ldr	w0, [x19, #0x1c]
100c0d760:     	ldr	w1, [x19, #0x8]
100c0d764:     	cmp	w0, w1
100c0d768:     	b.hs	0x100c0d88c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x60c>
100c0d76c:     	asr	w1, w0, #0
100c0d770:     	ldr	x2, [x19]
100c0d774:     	ldrb	w1, [x2, w1, uxtw #0]
100c0d778:     	cmp	w1, #0x22
100c0d77c:     	b.ne	0x100c0d88c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x60c>
100c0d780:     	add	w0, w0, #0x1
100c0d784:     	str	w0, [x19, #0x1c]
100c0d788:     	ldr	w20, [x19, #0x1c]
100c0d78c:     	str	w20, [sp, #0x398]
100c0d790:     	ldr	w0, [sp, #0x398]
100c0d794:     	ldr	w1, [x19, #0x8]
100c0d798:     	cmp	w0, w1
100c0d79c:     	b.ge	0x100c0e4c4 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1244>
100c0d7a0:     	ldr	w22, [sp, #0x398]
100c0d7a4:     	ldr	w0, [x19, #0x20]
100c0d7a8:     	sub	w0, w22, w0
100c0d7ac:     	add	w23, w0, #0x40
100c0d7b0:     	cmp	w23, #0x40
100c0d7b4:     	b.hs	0x100c0d898 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x618>
100c0d7b8:     	ldr	x0, [x19, #0x28]
100c0d7bc:     	lsr	x0, x0, x23
100c0d7c0:     	cmp	w23, #0x40
100c0d7c4:     	b.hs	0x100c0d7e0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x560>
100c0d7c8:     	cbz	x0, 0x100c0d9d8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x758>
100c0d7cc:     	ldr	w1, [sp, #0x398]
100c0d7d0:     	rbit	x0, x0
100c0d7d4:     	clz	x0, x0
100c0d7d8:     	add	w0, w1, w0
100c0d7dc:     	str	w0, [sp, #0x398]
100c0d7e0:     	ldr	w0, [sp, #0x398]
100c0d7e4:     	mov	w1, w0
100c0d7e8:     	add	w1, w1, #0x1
100c0d7ec:     	str	w1, [sp, #0x398]
100c0d7f0:     	ldr	w1, [x19, #0x8]
100c0d7f4:     	cmp	w0, w1
100c0d7f8:     	b.hs	0x100c0ecd8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a58>
100c0d7fc:     	ldr	x1, [x19]
100c0d800:     	ldrb	w22, [x1, w0, uxtw #0]
100c0d804:     	cmp	w22, #0x22
100c0d808:     	b.ne	0x100c0d9e4 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x764>
100c0d80c:     	ldr	w0, [sp, #0x398]
100c0d810:     	str	w0, [x19, #0x1c]
100c0d814:     	ldr	w0, [sp, #0x398]
100c0d818:     	sub	w0, w0, w20
100c0d81c:     	sub	w22, w0, #0x1
100c0d820:     	mov	w0, w20
100c0d824:     	add	x1, x0, w22, uxtw
100c0d828:     	ldr	w2, [x19, #0x8]
100c0d82c:     	cmp	x1, x2
100c0d830:     	b.hi	0x100c0ecb8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a38>
100c0d834:     	ldr	x1, [x19]
100c0d838:     	add	x20, x1, x0
100c0d83c:     	ldr	w0, [x19, #0x1c]
100c0d840:     	ldr	w1, [x19, #0x8]
100c0d844:     	sub	w2, w1, #0x2
100c0d848:     	cmp	w0, w2
100c0d84c:     	b.ge	0x100c0e500 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1280>
100c0d850:     	cmp	w0, w1
100c0d854:     	b.hs	0x100c0ecd8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a58>
100c0d858:     	ldr	x2, [x19]
100c0d85c:     	ldrb	w2, [x2, w0, uxtw #0]
100c0d860:     	cmp	w2, #0x3a
100c0d864:     	b.ne	0x100c0e500 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1280>
100c0d868:     	add	w2, w0, #0x1
100c0d86c:     	ldr	x3, [x19]
100c0d870:     	ldrb	w3, [x3, w2, uxtw #0]
100c0d874:     	cmp	w3, #0x20
100c0d878:     	b.eq	0x100c0e4e0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1260>
100c0d87c:     	cmp	w3, #0x20
100c0d880:     	b.le	0x100c0e500 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1280>
100c0d884:     	str	w2, [x19, #0x1c]
100c0d888:     	b	0x100c0d520 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x2a0>
100c0d88c:     	mov	x0, x19
100c0d890:     	bl	0x1001ed5e0 <_JsonSkim_JsonSkim_ProjectionReader__Fail>
100c0d894:     	b	0x100c0d788 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x508>
100c0d898:     	ldr	w0, [x19, #0x8]
100c0d89c:     	sub	w0, w0, #0x40
100c0d8a0:     	cmp	w22, w0
100c0d8a4:     	b.gt	0x100c0d7b8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x538>
100c0d8a8:     	ldr	x0, [x19]
100c0d8ac:     	sxtw	x1, w22
100c0d8b0:     	ldr	q0, [x0, x1]
100c0d8b4:     	str	q0, [sp, #0x380]
100c0d8b8:     	add	w1, w22, #0x10
100c0d8bc:     	sxtw	x1, w1
100c0d8c0:     	ldr	q1, [x0, x1]
100c0d8c4:     	str	q1, [sp, #0x370]
100c0d8c8:     	add	w1, w22, #0x20
100c0d8cc:     	sxtw	x1, w1
100c0d8d0:     	ldr	q2, [x0, x1]
100c0d8d4:     	str	q2, [sp, #0x360]
100c0d8d8:     	add	w1, w22, #0x30
100c0d8dc:     	sxtw	x1, w1
100c0d8e0:     	ldr	q3, [x0, x1]
100c0d8e4:     	str	q3, [sp, #0x350]
100c0d8e8:     	orr.16b	v16, v0, v1
100c0d8ec:     	orr.16b	v17, v2, v3
100c0d8f0:     	orr.16b	v16, v16, v17
100c0d8f4:     	umaxv.16b	b16, v16
100c0d8f8:     	umov.b	w0, v16[0]
100c0d8fc:     	cmp	w0, #0x80
100c0d900:     	b.lt	0x100c0d934 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x6b4>
100c0d904:     	ldp	x0, x1, [x19]
100c0d908:     	mov	w2, w22
100c0d90c:     	bl	0x1001f0d00 <_JsonSkim_JsonSkim_ProjectionUtf8__IsValidStringBlock>
100c0d910:     	cbnz	w0, 0x100c0d9cc <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x74c>
100c0d914:     	ldrb	w0, [x19, #0x14]
100c0d918:     	cbnz	w0, 0x100c0d924 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x6a4>
100c0d91c:     	mov	x0, x19
100c0d920:     	bl	0x1001ed5e0 <_JsonSkim_JsonSkim_ProjectionReader__Fail>
100c0d924:     	mov	w0, #0x1                ; =1
100c0d928:     	strb	w0, [x19, #0x15]
100c0d92c:     	ldp	q1, q0, [sp, #0x370]
100c0d930:     	ldp	q3, q2, [sp, #0x350]
100c0d934:     	movi.16b	v8, #0x22
100c0d938:     	cmeq.16b	v16, v0, v8
100c0d93c:     	movi.16b	v9, #0x5c
100c0d940:     	cmeq.16b	v17, v0, v9
100c0d944:     	orr.16b	v16, v16, v17
100c0d948:     	movi.16b	v10, #0x20
100c0d94c:     	cmhi.16b	v17, v10, v0
100c0d950:     	orr.16b	v16, v16, v17
100c0d954:     	cmeq.16b	v17, v1, v8
100c0d958:     	cmeq.16b	v18, v1, v9
100c0d95c:     	orr.16b	v17, v17, v18
100c0d960:     	cmhi.16b	v18, v10, v1
100c0d964:     	orr.16b	v17, v17, v18
100c0d968:     	cmeq.16b	v18, v2, v8
100c0d96c:     	cmeq.16b	v19, v2, v9
100c0d970:     	orr.16b	v18, v18, v19
100c0d974:     	cmhi.16b	v19, v10, v2
100c0d978:     	orr.16b	v18, v18, v19
100c0d97c:     	cmeq.16b	v19, v3, v8
100c0d980:     	cmeq.16b	v20, v3, v9
100c0d984:     	orr.16b	v19, v19, v20
100c0d988:     	cmhi.16b	v20, v10, v3
100c0d98c:     	orr.16b	v19, v19, v20
100c0d990:     	ldr	q20, 0x100c0ece0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a60>
100c0d994:     	and.16b	v16, v16, v20
100c0d998:     	and.16b	v17, v17, v20
100c0d99c:     	addp.16b	v16, v16, v17
100c0d9a0:     	and.16b	v17, v18, v20
100c0d9a4:     	and.16b	v18, v19, v20
100c0d9a8:     	addp.16b	v17, v17, v18
100c0d9ac:     	addp.16b	v16, v16, v17
100c0d9b0:     	addp.16b	v16, v16, v16
100c0d9b4:     	mov.d	x0, v16[0]
100c0d9b8:     	str	x0, [x19, #0x28]
100c0d9bc:     	add	w0, w22, #0x40
100c0d9c0:     	str	w0, [x19, #0x20]
100c0d9c4:     	mov	w23, wzr
100c0d9c8:     	b	0x100c0d7b8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x538>
100c0d9cc:     	ldp	q1, q0, [sp, #0x370]
100c0d9d0:     	ldp	q3, q2, [sp, #0x350]
100c0d9d4:     	b	0x100c0d934 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x6b4>
100c0d9d8:     	ldr	w0, [x19, #0x20]
100c0d9dc:     	str	w0, [sp, #0x398]
100c0d9e0:     	b	0x100c0d790 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x510>
100c0d9e4:     	cmp	w22, #0x5c
100c0d9e8:     	b.ne	0x100c0e4a4 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1224>
100c0d9ec:     	mov	w21, #0x1               ; =1
100c0d9f0:     	ldp	x0, x1, [x19]
100c0d9f4:     	add	x2, sp, #0x398
100c0d9f8:     	add	x3, sp, #0x390
100c0d9fc:     	bl	0x1001edbd0 <_JsonSkim_JsonSkim_ProjectionReader__TryReadEscape>
100c0da00:     	cbz	w0, 0x100c0e4ac <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x122c>
100c0da04:     	b	0x100c0d790 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x510>
100c0da08:     	mov	x0, x20
100c0da0c:     	adrp	x1, 0x101c34000 <_g_compilerEmbeddedKnobsBlob_key_22+0xc>
100c0da10:     	add	x1, x1, #0x2d0
100c0da14:     	ldr	w2, [x0]
100c0da18:     	ldur	w0, [x0, #0x3]
100c0da1c:     	ldr	w3, [x1]
100c0da20:     	ldur	w1, [x1, #0x3]
100c0da24:     	cmp	w2, w3
100c0da28:     	ccmp	w0, w1, #0x0, eq
100c0da2c:     	cset	x23, eq
100c0da30:     	b	0x100c0d530 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x2b0>
100c0da34:     	adrp	x0, 0x101c34000 <_g_compilerEmbeddedKnobsBlob_key_22+0xc>
100c0da38:     	add	x0, x0, #0x300
100c0da3c:     	ldr	x1, [x20]
100c0da40:     	ldur	x2, [x20, #0x4]
100c0da44:     	ldr	x3, [x0]
100c0da48:     	ldur	x0, [x0, #0x4]
100c0da4c:     	cmp	x1, x3
100c0da50:     	ccmp	x2, x0, #0x0, eq
100c0da54:     	cset	x21, eq
100c0da58:     	b	0x100c0d544 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x2c4>
100c0da5c:     	ldr	w0, [x19, #0x8]
100c0da60:     	sub	w0, w0, #0x40
100c0da64:     	cmp	w20, w0
100c0da68:     	b.gt	0x100c0d5d4 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x354>
100c0da6c:     	ldr	x0, [x19]
100c0da70:     	sxtw	x1, w20
100c0da74:     	ldr	q0, [x0, x1]
100c0da78:     	str	q0, [sp, #0x60]
100c0da7c:     	add	w1, w20, #0x10
100c0da80:     	sxtw	x1, w1
100c0da84:     	ldr	q1, [x0, x1]
100c0da88:     	str	q1, [sp, #0x50]
100c0da8c:     	add	w1, w20, #0x20
100c0da90:     	sxtw	x1, w1
100c0da94:     	ldr	q2, [x0, x1]
100c0da98:     	str	q2, [sp, #0x40]
100c0da9c:     	add	w1, w20, #0x30
100c0daa0:     	sxtw	x1, w1
100c0daa4:     	ldr	q3, [x0, x1]
100c0daa8:     	str	q3, [sp, #0x30]
100c0daac:     	orr.16b	v16, v0, v1
100c0dab0:     	orr.16b	v17, v2, v3
100c0dab4:     	orr.16b	v16, v16, v17
100c0dab8:     	umaxv.16b	b16, v16
100c0dabc:     	umov.b	w0, v16[0]
100c0dac0:     	cmp	w0, #0x80
100c0dac4:     	b.lt	0x100c0daf8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x878>
100c0dac8:     	ldp	x0, x1, [x19]
100c0dacc:     	mov	w2, w20
100c0dad0:     	bl	0x1001f0d00 <_JsonSkim_JsonSkim_ProjectionUtf8__IsValidStringBlock>
100c0dad4:     	cbnz	w0, 0x100c0db90 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x910>
100c0dad8:     	ldrb	w0, [x19, #0x14]
100c0dadc:     	cbnz	w0, 0x100c0dae8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x868>
100c0dae0:     	mov	x0, x19
100c0dae4:     	bl	0x1001ed5e0 <_JsonSkim_JsonSkim_ProjectionReader__Fail>
100c0dae8:     	mov	w1, #0x1                ; =1
100c0daec:     	strb	w1, [x19, #0x15]
100c0daf0:     	ldp	q1, q0, [sp, #0x50]
100c0daf4:     	ldp	q3, q2, [sp, #0x30]
100c0daf8:     	movi.16b	v8, #0x22
100c0dafc:     	cmeq.16b	v16, v0, v8
100c0db00:     	movi.16b	v9, #0x5c
100c0db04:     	cmeq.16b	v17, v0, v9
100c0db08:     	orr.16b	v16, v16, v17
100c0db0c:     	movi.16b	v10, #0x20
100c0db10:     	cmhi.16b	v17, v10, v0
100c0db14:     	orr.16b	v16, v16, v17
100c0db18:     	cmeq.16b	v17, v1, v8
100c0db1c:     	cmeq.16b	v18, v1, v9
100c0db20:     	orr.16b	v17, v17, v18
100c0db24:     	cmhi.16b	v18, v10, v1
100c0db28:     	orr.16b	v17, v17, v18
100c0db2c:     	cmeq.16b	v18, v2, v8
100c0db30:     	cmeq.16b	v19, v2, v9
100c0db34:     	orr.16b	v18, v18, v19
100c0db38:     	cmhi.16b	v19, v10, v2
100c0db3c:     	orr.16b	v18, v18, v19
100c0db40:     	cmeq.16b	v19, v3, v8
100c0db44:     	cmeq.16b	v20, v3, v9
100c0db48:     	orr.16b	v19, v19, v20
100c0db4c:     	cmhi.16b	v20, v10, v3
100c0db50:     	orr.16b	v19, v19, v20
100c0db54:     	ldr	q20, 0x100c0ece0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a60>
100c0db58:     	and.16b	v16, v16, v20
100c0db5c:     	and.16b	v17, v17, v20
100c0db60:     	addp.16b	v16, v16, v17
100c0db64:     	and.16b	v17, v18, v20
100c0db68:     	and.16b	v18, v19, v20
100c0db6c:     	addp.16b	v17, v17, v18
100c0db70:     	addp.16b	v16, v16, v17
100c0db74:     	addp.16b	v16, v16, v16
100c0db78:     	mov.d	x1, v16[0]
100c0db7c:     	str	x1, [x19, #0x28]
100c0db80:     	add	w1, w20, #0x40
100c0db84:     	str	w1, [x19, #0x20]
100c0db88:     	mov	w21, wzr
100c0db8c:     	b	0x100c0d5d4 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x354>
100c0db90:     	ldp	q1, q0, [sp, #0x50]
100c0db94:     	ldp	q3, q2, [sp, #0x30]
100c0db98:     	b	0x100c0daf8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x878>
100c0db9c:     	cmp	w20, #0x39
100c0dba0:     	b.le	0x100c0ead4 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1854>
100c0dba4:     	cmp	w20, #0x66
100c0dba8:     	b.ne	0x100c0dc20 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x9a0>
100c0dbac:     	ldp	x0, x1, [x19]
100c0dbb0:     	stp	x0, x1, [sp, #0x70]
100c0dbb4:     	ldr	w0, [x19, #0x1c]
100c0dbb8:     	ldr	w1, [sp, #0x78]
100c0dbbc:     	sub	w1, w1, w0
100c0dbc0:     	mov	w2, w0
100c0dbc4:     	add	x2, x2, w1, uxtw
100c0dbc8:     	ldr	w3, [sp, #0x78]
100c0dbcc:     	cmp	x2, x3
100c0dbd0:     	b.hi	0x100c0ecb8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a38>
100c0dbd4:     	ldr	x2, [sp, #0x70]
100c0dbd8:     	mov	w0, w0
100c0dbdc:     	add	x0, x2, x0
100c0dbe0:     	cmp	w1, #0x5
100c0dbe4:     	b.lt	0x100c0eac8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1848>
100c0dbe8:     	adrp	x1, 0x101c34000 <_g_compilerEmbeddedKnobsBlob_key_22+0xc>
100c0dbec:     	add	x1, x1, #0x2a8
100c0dbf0:     	ldr	w2, [x0]
100c0dbf4:     	ldur	w0, [x0, #0x1]
100c0dbf8:     	ldr	w3, [x1]
100c0dbfc:     	ldur	w1, [x1, #0x1]
100c0dc00:     	cmp	w2, w3
100c0dc04:     	ccmp	w0, w1, #0x0, eq
100c0dc08:     	cset	x0, eq
100c0dc0c:     	cbz	w0, 0x100c0eac8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1848>
100c0dc10:     	ldr	w0, [x19, #0x1c]
100c0dc14:     	add	w0, w0, #0x5
100c0dc18:     	str	w0, [x19, #0x1c]
100c0dc1c:     	b	0x100c0d3cc <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x14c>
100c0dc20:     	cmp	w20, #0x6e
100c0dc24:     	b.eq	0x100c0ea70 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x17f0>
100c0dc28:     	cmp	w20, #0x74
100c0dc2c:     	b.ne	0x100c0eac8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1848>
100c0dc30:     	ldp	x0, x1, [x19]
100c0dc34:     	stp	x0, x1, [sp, #0x70]
100c0dc38:     	ldr	w0, [x19, #0x1c]
100c0dc3c:     	ldr	w1, [sp, #0x78]
100c0dc40:     	sub	w1, w1, w0
100c0dc44:     	mov	w2, w0
100c0dc48:     	add	x2, x2, w1, uxtw
100c0dc4c:     	ldr	w3, [sp, #0x78]
100c0dc50:     	cmp	x2, x3
100c0dc54:     	b.hi	0x100c0ecb8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a38>
100c0dc58:     	ldr	x2, [sp, #0x70]
100c0dc5c:     	mov	w0, w0
100c0dc60:     	add	x0, x2, x0
100c0dc64:     	cmp	w1, #0x4
100c0dc68:     	b.lt	0x100c0eac8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1848>
100c0dc6c:     	adrp	x1, 0x101c34000 <_g_compilerEmbeddedKnobsBlob_key_22+0xc>
100c0dc70:     	add	x1, x1, #0x2b0
100c0dc74:     	ldr	w0, [x0]
100c0dc78:     	ldr	w1, [x1]
100c0dc7c:     	cmp	w0, w1
100c0dc80:     	cset	x0, eq
100c0dc84:     	cbz	w0, 0x100c0eac8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1848>
100c0dc88:     	ldr	w0, [x19, #0x1c]
100c0dc8c:     	add	w0, w0, #0x4
100c0dc90:     	str	w0, [x19, #0x1c]
100c0dc94:     	b	0x100c0d3cc <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x14c>
100c0dc98:     	ldp	x0, x1, [x19]
100c0dc9c:     	stp	x0, x1, [sp, #0x1d0]
100c0dca0:     	ldr	w0, [x19, #0x1c]
100c0dca4:     	ldr	w1, [sp, #0x1d8]
100c0dca8:     	sub	w1, w1, w0
100c0dcac:     	mov	w0, w0
100c0dcb0:     	add	x2, x0, w1, uxtw
100c0dcb4:     	ldr	w3, [sp, #0x1d8]
100c0dcb8:     	cmp	x2, x3
100c0dcbc:     	b.hi	0x100c0ecb8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a38>
100c0dcc0:     	ldr	x2, [sp, #0x1d0]
100c0dcc4:     	add	x0, x2, x0
100c0dcc8:     	cmp	w1, #0x4
100c0dccc:     	b.lt	0x100c0dcec <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xa6c>
100c0dcd0:     	adrp	x1, 0x101c34000 <_g_compilerEmbeddedKnobsBlob_key_22+0xc>
100c0dcd4:     	add	x1, x1, #0x2a0
100c0dcd8:     	ldr	w0, [x0]
100c0dcdc:     	ldr	w1, [x1]
100c0dce0:     	cmp	w0, w1
100c0dce4:     	cset	x0, eq
100c0dce8:     	cbnz	w0, 0x100c0e83c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x15bc>
100c0dcec:     	mov	w0, wzr
100c0dcf0:     	cbnz	w0, 0x100c0e994 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1714>
100c0dcf4:     	movi.16b	v16, #0x0
100c0dcf8:     	stp	q16, q16, [sp, #0x110]
100c0dcfc:     	stp	q16, q16, [sp, #0x130]
100c0dd00:     	stp	q16, q16, [sp, #0x150]
100c0dd04:     	stp	q16, q16, [sp, #0x170]
100c0dd08:     	stp	q16, q16, [sp, #0x190]
100c0dd0c:     	stp	q16, q16, [sp, #0x1b0]
100c0dd10:     	ldr	w20, [x19, #0x1c]
100c0dd14:     	str	wzr, [sp, #0x108]
100c0dd18:     	str	wzr, [sp, #0x100]
100c0dd1c:     	mov	w21, wzr
100c0dd20:     	ldr	w0, [x19, #0x1c]
100c0dd24:     	ldr	w1, [x19, #0x8]
100c0dd28:     	cmp	w0, w1
100c0dd2c:     	b.hs	0x100c0e850 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x15d0>
100c0dd30:     	asr	w2, w0, #0
100c0dd34:     	cmp	w2, w1
100c0dd38:     	b.hs	0x100c0ecd8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a58>
100c0dd3c:     	ldr	x1, [x19]
100c0dd40:     	ldrb	w1, [x1, w2, uxtw #0]
100c0dd44:     	cmp	w1, #0x22
100c0dd48:     	b.ne	0x100c0e850 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x15d0>
100c0dd4c:     	add	w0, w0, #0x1
100c0dd50:     	str	w0, [x19, #0x1c]
100c0dd54:     	ldr	w22, [x19, #0x1c]
100c0dd58:     	str	w22, [sp, #0x108]
100c0dd5c:     	ldr	w0, [sp, #0x108]
100c0dd60:     	ldr	w1, [x19, #0x8]
100c0dd64:     	cmp	w0, w1
100c0dd68:     	b.ge	0x100c0e8d0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1650>
100c0dd6c:     	ldr	w23, [sp, #0x108]
100c0dd70:     	ldr	w0, [x19, #0x20]
100c0dd74:     	sub	w0, w23, w0
100c0dd78:     	add	w24, w0, #0x40
100c0dd7c:     	cmp	w24, #0x40
100c0dd80:     	b.hs	0x100c0dee4 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xc64>
100c0dd84:     	ldr	x0, [x19, #0x28]
100c0dd88:     	lsr	x0, x0, x24
100c0dd8c:     	cmp	w24, #0x40
100c0dd90:     	b.hs	0x100c0ddac <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xb2c>
100c0dd94:     	cbz	x0, 0x100c0dffc <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xd7c>
100c0dd98:     	ldr	w1, [sp, #0x108]
100c0dd9c:     	rbit	x0, x0
100c0dda0:     	clz	x0, x0
100c0dda4:     	add	w0, w1, w0
100c0dda8:     	str	w0, [sp, #0x108]
100c0ddac:     	ldr	w0, [sp, #0x108]
100c0ddb0:     	mov	w1, w0
100c0ddb4:     	add	w1, w1, #0x1
100c0ddb8:     	str	w1, [sp, #0x108]
100c0ddbc:     	ldr	w1, [x19, #0x8]
100c0ddc0:     	cmp	w0, w1
100c0ddc4:     	b.hs	0x100c0ecd8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a58>
100c0ddc8:     	ldr	x1, [x19]
100c0ddcc:     	ldrb	w23, [x1, w0, uxtw #0]
100c0ddd0:     	cmp	w23, #0x22
100c0ddd4:     	b.ne	0x100c0e88c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x160c>
100c0ddd8:     	ldr	w0, [sp, #0x108]
100c0dddc:     	str	w0, [x19, #0x1c]
100c0dde0:     	ldr	w0, [sp, #0x108]
100c0dde4:     	sub	w0, w0, w22
100c0dde8:     	sub	w23, w0, #0x1
100c0ddec:     	mov	w0, w22
100c0ddf0:     	add	x1, x0, w23, uxtw
100c0ddf4:     	ldr	w2, [x19, #0x8]
100c0ddf8:     	cmp	x1, x2
100c0ddfc:     	b.hi	0x100c0ecb8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a38>
100c0de00:     	ldr	x1, [x19]
100c0de04:     	add	x22, x1, x0
100c0de08:     	cbnz	w21, 0x100c0e944 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x16c4>
100c0de0c:     	adrp	x0, 0x102921000 <___NONGCSTATICSPerfolizer_Perfolizer_Horology_TimeInterval+0x38>
100c0de10:     	add	x0, x0, #0x9a0
100c0de14:     	ldapur	x0, [x0, #-0x8]
100c0de18:     	cbnz	x0, 0x100c0e8ec <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x166c>
100c0de1c:     	adrp	x2, 0x1026ad000 <___GCSTATICSMicrosoft_CodeAnalysis_CSharp_Microsoft_CodeAnalysis_CSharp_Symbols_SourceMemberContainerTypeSymbol_DeclaredMembersAndInitializers>
100c0de20:     	add	x2, x2, #0xd00
100c0de24:     	ldr	x2, [x2]
100c0de28:     	ldr	x20, [x2, #0x8]
100c0de2c:     	ldrsb	wzr, [x20]
100c0de30:     	cbz	w23, 0x100c0e8f4 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1674>
100c0de34:     	str	x22, [sp, #0xb8]
100c0de38:     	cbz	x22, 0x100c0ec80 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a00>
100c0de3c:     	add	x2, sp, #0xa8
100c0de40:     	add	x3, sp, #0xa0
100c0de44:     	mov	x0, x22
100c0de48:     	mov	w1, w23
100c0de4c:     	bl	0x100e28360 <_S_P_CoreLib_System_Text_Unicode_Utf8Utility__GetPointerToFirstInvalidByte>
100c0de50:     	sub	w3, w0, w22
100c0de54:     	ldr	w0, [sp, #0xa8]
100c0de58:     	add	w21, w3, w0
100c0de5c:     	cmp	w3, w23
100c0de60:     	b.ne	0x100c0e8fc <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x167c>
100c0de64:     	cbz	w21, 0x100c0e918 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1698>
100c0de68:     	sxtw	x1, w21
100c0de6c:     	adrp	x0, 0x102b00000 <__ZTV73System_Net_Sockets_System_Net_Sockets_SocketAsyncContext_ReceiveOperation+0x80>
100c0de70:     	add	x0, x0, #0xb30
100c0de74:     	bl	0x1000969f4 <_RhNewString>
100c0de78:     	mov	x24, x0
100c0de7c:     	ldrsb	wzr, [x24]
100c0de80:     	add	x4, x24, #0xc
100c0de84:     	str	x4, [sp, #0xb0]
100c0de88:     	ldr	x25, [sp, #0xb0]
100c0de8c:     	cbz	x25, 0x100c0ec98 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a18>
100c0de90:     	orr	w4, w23, w21
100c0de94:     	tbnz	w4, #0x1f, 0x100c0eca8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a28>
100c0de98:     	add	x4, sp, #0x98
100c0de9c:     	add	x5, sp, #0x90
100c0dea0:     	mov	x0, x22
100c0dea4:     	mov	w1, w23
100c0dea8:     	mov	x2, x25
100c0deac:     	mov	w3, w21
100c0deb0:     	bl	0x100e276c0 <_S_P_CoreLib_System_Text_Unicode_Utf8Utility__TranscodeToUtf16>
100c0deb4:     	ldr	w0, [sp, #0x98]
100c0deb8:     	sub	w5, w0, w22
100c0debc:     	ldr	x0, [sp, #0x90]
100c0dec0:     	sub	x0, x0, x25
100c0dec4:     	add	x0, x0, x0, lsr #63
100c0dec8:     	asr	x6, x0, #1
100c0decc:     	cmp	w5, w23
100c0ded0:     	b.ne	0x100c0e924 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x16a4>
100c0ded4:     	str	xzr, [sp, #0xb0]
100c0ded8:     	stp	xzr, xzr, [sp, #0xb0]
100c0dedc:     	str	x24, [sp, #0x3f8]
100c0dee0:     	b	0x100c0d3cc <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x14c>
100c0dee4:     	ldr	w0, [x19, #0x8]
100c0dee8:     	sub	w0, w0, #0x40
100c0deec:     	cmp	w23, w0
100c0def0:     	b.gt	0x100c0dd84 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xb04>
100c0def4:     	ldr	x0, [x19]
100c0def8:     	sxtw	x1, w23
100c0defc:     	ldr	q0, [x0, x1]
100c0df00:     	str	q0, [sp, #0xf0]
100c0df04:     	add	w1, w23, #0x10
100c0df08:     	sxtw	x1, w1
100c0df0c:     	ldr	q1, [x0, x1]
100c0df10:     	str	q1, [sp, #0xe0]
100c0df14:     	add	w1, w23, #0x20
100c0df18:     	sxtw	x1, w1
100c0df1c:     	ldr	q2, [x0, x1]
100c0df20:     	str	q2, [sp, #0xd0]
100c0df24:     	add	w1, w23, #0x30
100c0df28:     	sxtw	x1, w1
100c0df2c:     	ldr	q3, [x0, x1]
100c0df30:     	str	q3, [sp, #0xc0]
100c0df34:     	orr.16b	v16, v0, v1
100c0df38:     	orr.16b	v17, v2, v3
100c0df3c:     	orr.16b	v16, v16, v17
100c0df40:     	umaxv.16b	b16, v16
100c0df44:     	umov.b	w0, v16[0]
100c0df48:     	cmp	w0, #0x80
100c0df4c:     	b.lt	0x100c0df64 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xce4>
100c0df50:     	ldp	x0, x1, [x19]
100c0df54:     	mov	w2, w23
100c0df58:     	bl	0x1001f0d00 <_JsonSkim_JsonSkim_ProjectionUtf8__IsValidStringBlock>
100c0df5c:     	cbnz	w0, 0x100c0e880 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1600>
100c0df60:     	b	0x100c0e85c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x15dc>
100c0df64:     	movi.16b	v8, #0x22
100c0df68:     	cmeq.16b	v16, v0, v8
100c0df6c:     	movi.16b	v9, #0x5c
100c0df70:     	cmeq.16b	v17, v0, v9
100c0df74:     	orr.16b	v16, v16, v17
100c0df78:     	movi.16b	v10, #0x20
100c0df7c:     	cmhi.16b	v17, v10, v0
100c0df80:     	orr.16b	v16, v16, v17
100c0df84:     	cmeq.16b	v17, v1, v8
100c0df88:     	cmeq.16b	v18, v1, v9
100c0df8c:     	orr.16b	v17, v17, v18
100c0df90:     	cmhi.16b	v18, v10, v1
100c0df94:     	orr.16b	v17, v17, v18
100c0df98:     	cmeq.16b	v18, v2, v8
100c0df9c:     	cmeq.16b	v19, v2, v9
100c0dfa0:     	orr.16b	v18, v18, v19
100c0dfa4:     	cmhi.16b	v19, v10, v2
100c0dfa8:     	orr.16b	v18, v18, v19
100c0dfac:     	cmeq.16b	v19, v3, v8
100c0dfb0:     	cmeq.16b	v20, v3, v9
100c0dfb4:     	orr.16b	v19, v19, v20
100c0dfb8:     	cmhi.16b	v20, v10, v3
100c0dfbc:     	orr.16b	v19, v19, v20
100c0dfc0:     	ldr	q20, 0x100c0ece0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a60>
100c0dfc4:     	and.16b	v16, v16, v20
100c0dfc8:     	and.16b	v17, v17, v20
100c0dfcc:     	addp.16b	v16, v16, v17
100c0dfd0:     	and.16b	v17, v18, v20
100c0dfd4:     	and.16b	v18, v19, v20
100c0dfd8:     	addp.16b	v17, v17, v18
100c0dfdc:     	addp.16b	v16, v16, v17
100c0dfe0:     	addp.16b	v16, v16, v16
100c0dfe4:     	mov.d	x0, v16[0]
100c0dfe8:     	str	x0, [x19, #0x28]
100c0dfec:     	add	w0, w23, #0x40
100c0dff0:     	str	w0, [x19, #0x20]
100c0dff4:     	mov	w24, wzr
100c0dff8:     	b	0x100c0dd84 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xb04>
100c0dffc:     	ldr	w0, [x19, #0x20]
100c0e000:     	str	w0, [sp, #0x108]
100c0e004:     	b	0x100c0dd5c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xadc>
100c0e008:     	add	x0, sp, #0x320
100c0e00c:     	ldp	x1, x17, [x19]
100c0e010:     	stp	x1, x17, [x0]
100c0e014:     	ldr	w0, [x19, #0x1c]
100c0e018:     	ldr	w1, [sp, #0x328]
100c0e01c:     	sub	w1, w1, w0
100c0e020:     	mov	w0, w0
100c0e024:     	add	x2, x0, w1, uxtw
100c0e028:     	ldr	w3, [sp, #0x328]
100c0e02c:     	cmp	x2, x3
100c0e030:     	b.hi	0x100c0ecb8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a38>
100c0e034:     	ldr	x2, [sp, #0x320]
100c0e038:     	add	x0, x2, x0
100c0e03c:     	cmp	w1, #0x4
100c0e040:     	b.lt	0x100c0e060 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xde0>
100c0e044:     	adrp	x1, 0x101c34000 <_g_compilerEmbeddedKnobsBlob_key_22+0xc>
100c0e048:     	add	x1, x1, #0x2a0
100c0e04c:     	ldr	w0, [x0]
100c0e050:     	ldr	w1, [x1]
100c0e054:     	cmp	w0, w1
100c0e058:     	cset	x0, eq
100c0e05c:     	cbnz	w0, 0x100c0e6e8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1468>
100c0e060:     	add	x0, sp, #0x260
100c0e064:     	movi.16b	v16, #0x0
100c0e068:     	stp	q16, q16, [x0]
100c0e06c:     	stp	q16, q16, [x0, #0x20]
100c0e070:     	stp	q16, q16, [x0, #0x40]
100c0e074:     	stp	q16, q16, [x0, #0x60]
100c0e078:     	stp	q16, q16, [x0, #0x80]
100c0e07c:     	stp	q16, q16, [x0, #0xa0]
100c0e080:     	ldr	w20, [x19, #0x1c]
100c0e084:     	str	wzr, [sp, #0x258]
100c0e088:     	str	wzr, [sp, #0x250]
100c0e08c:     	mov	w21, wzr
100c0e090:     	ldr	w0, [x19, #0x1c]
100c0e094:     	ldr	w1, [x19, #0x8]
100c0e098:     	cmp	w0, w1
100c0e09c:     	b.hs	0x100c0e6fc <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x147c>
100c0e0a0:     	asr	w2, w0, #0
100c0e0a4:     	cmp	w2, w1
100c0e0a8:     	b.hs	0x100c0ecd8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a58>
100c0e0ac:     	ldr	x1, [x19]
100c0e0b0:     	ldrb	w1, [x1, w2, uxtw #0]
100c0e0b4:     	cmp	w1, #0x22
100c0e0b8:     	b.ne	0x100c0e6fc <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x147c>
100c0e0bc:     	add	w0, w0, #0x1
100c0e0c0:     	str	w0, [x19, #0x1c]
100c0e0c4:     	ldr	w22, [x19, #0x1c]
100c0e0c8:     	str	w22, [sp, #0x258]
100c0e0cc:     	ldr	w0, [sp, #0x258]
100c0e0d0:     	ldr	w1, [x19, #0x8]
100c0e0d4:     	cmp	w0, w1
100c0e0d8:     	b.ge	0x100c0e758 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x14d8>
100c0e0dc:     	ldr	w23, [sp, #0x258]
100c0e0e0:     	ldr	w0, [x19, #0x20]
100c0e0e4:     	sub	w0, w23, w0
100c0e0e8:     	add	w24, w0, #0x40
100c0e0ec:     	cmp	w24, #0x40
100c0e0f0:     	b.hs	0x100c0e25c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xfdc>
100c0e0f4:     	ldr	x0, [x19, #0x28]
100c0e0f8:     	lsr	x0, x0, x24
100c0e0fc:     	cmp	w24, #0x40
100c0e100:     	b.hs	0x100c0e11c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xe9c>
100c0e104:     	cbz	x0, 0x100c0e394 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1114>
100c0e108:     	ldr	w1, [sp, #0x258]
100c0e10c:     	rbit	x0, x0
100c0e110:     	clz	x0, x0
100c0e114:     	add	w0, w1, w0
100c0e118:     	str	w0, [sp, #0x258]
100c0e11c:     	ldr	w0, [sp, #0x258]
100c0e120:     	mov	w1, w0
100c0e124:     	add	w1, w1, #0x1
100c0e128:     	str	w1, [sp, #0x258]
100c0e12c:     	ldr	w1, [x19, #0x8]
100c0e130:     	cmp	w0, w1
100c0e134:     	b.hs	0x100c0ecd8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a58>
100c0e138:     	ldr	x1, [x19]
100c0e13c:     	ldrb	w23, [x1, w0, uxtw #0]
100c0e140:     	cmp	w23, #0x22
100c0e144:     	b.ne	0x100c0e714 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1494>
100c0e148:     	ldr	w0, [sp, #0x258]
100c0e14c:     	str	w0, [x19, #0x1c]
100c0e150:     	ldr	w0, [sp, #0x258]
100c0e154:     	sub	w0, w0, w22
100c0e158:     	sub	w23, w0, #0x1
100c0e15c:     	mov	w0, w22
100c0e160:     	add	x1, x0, w23, uxtw
100c0e164:     	ldr	w2, [x19, #0x8]
100c0e168:     	cmp	x1, x2
100c0e16c:     	b.hi	0x100c0ecb8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a38>
100c0e170:     	ldr	x1, [x19]
100c0e174:     	add	x22, x1, x0
100c0e178:     	cbnz	w21, 0x100c0e7cc <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x154c>
100c0e17c:     	adrp	x0, 0x102921000 <___NONGCSTATICSPerfolizer_Perfolizer_Horology_TimeInterval+0x38>
100c0e180:     	add	x0, x0, #0x9a0
100c0e184:     	ldapur	x0, [x0, #-0x8]
100c0e188:     	cbnz	x0, 0x100c0e774 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x14f4>
100c0e18c:     	adrp	x2, 0x1026ad000 <___GCSTATICSMicrosoft_CodeAnalysis_CSharp_Microsoft_CodeAnalysis_CSharp_Symbols_SourceMemberContainerTypeSymbol_DeclaredMembersAndInitializers>
100c0e190:     	add	x2, x2, #0xd00
100c0e194:     	ldr	x2, [x2]
100c0e198:     	ldr	x20, [x2, #0x8]
100c0e19c:     	ldrsb	wzr, [x20]
100c0e1a0:     	cbz	w23, 0x100c0e77c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x14fc>
100c0e1a4:     	str	x22, [sp, #0x208]
100c0e1a8:     	cbz	x22, 0x100c0ec80 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a00>
100c0e1ac:     	add	x2, sp, #0x1f8
100c0e1b0:     	add	x3, sp, #0x1f0
100c0e1b4:     	mov	x0, x22
100c0e1b8:     	mov	w1, w23
100c0e1bc:     	bl	0x100e28360 <_S_P_CoreLib_System_Text_Unicode_Utf8Utility__GetPointerToFirstInvalidByte>
100c0e1c0:     	sub	w3, w0, w22
100c0e1c4:     	ldr	w0, [sp, #0x1f8]
100c0e1c8:     	add	w21, w3, w0
100c0e1cc:     	cmp	w3, w23
100c0e1d0:     	b.ne	0x100c0e784 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1504>
100c0e1d4:     	cbz	w21, 0x100c0e7a0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1520>
100c0e1d8:     	sxtw	x1, w21
100c0e1dc:     	adrp	x0, 0x102b00000 <__ZTV73System_Net_Sockets_System_Net_Sockets_SocketAsyncContext_ReceiveOperation+0x80>
100c0e1e0:     	add	x0, x0, #0xb30
100c0e1e4:     	bl	0x1000969f4 <_RhNewString>
100c0e1e8:     	mov	x24, x0
100c0e1ec:     	ldrsb	wzr, [x24]
100c0e1f0:     	add	x4, x24, #0xc
100c0e1f4:     	str	x4, [sp, #0x200]
100c0e1f8:     	ldr	x25, [sp, #0x200]
100c0e1fc:     	cbz	x25, 0x100c0ec60 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x19e0>
100c0e200:     	orr	w4, w23, w21
100c0e204:     	tbnz	w4, #0x1f, 0x100c0ec70 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x19f0>
100c0e208:     	add	x4, sp, #0x1e8
100c0e20c:     	add	x5, sp, #0x1e0
100c0e210:     	mov	x0, x22
100c0e214:     	mov	w1, w23
100c0e218:     	mov	x2, x25
100c0e21c:     	mov	w3, w21
100c0e220:     	bl	0x100e276c0 <_S_P_CoreLib_System_Text_Unicode_Utf8Utility__TranscodeToUtf16>
100c0e224:     	ldr	w0, [sp, #0x1e8]
100c0e228:     	sub	w5, w0, w22
100c0e22c:     	ldr	x0, [sp, #0x1e0]
100c0e230:     	sub	x0, x0, x25
100c0e234:     	add	x0, x0, x0, lsr #63
100c0e238:     	asr	x6, x0, #1
100c0e23c:     	cmp	w5, w23
100c0e240:     	b.ne	0x100c0e7ac <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x152c>
100c0e244:     	str	xzr, [sp, #0x200]
100c0e248:     	str	xzr, [sp, #0x200]
100c0e24c:     	str	xzr, [sp, #0x208]
100c0e250:     	mov	x20, x24
100c0e254:     	str	x20, [sp, #0x3f0]
100c0e258:     	b	0x100c0d3cc <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x14c>
100c0e25c:     	ldr	w0, [x19, #0x8]
100c0e260:     	sub	w0, w0, #0x40
100c0e264:     	cmp	w23, w0
100c0e268:     	b.gt	0x100c0e0f4 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xe74>
100c0e26c:     	ldr	x0, [x19]
100c0e270:     	sxtw	x1, w23
100c0e274:     	ldr	q0, [x0, x1]
100c0e278:     	str	q0, [sp, #0x240]
100c0e27c:     	add	w1, w23, #0x10
100c0e280:     	sxtw	x1, w1
100c0e284:     	ldr	q1, [x0, x1]
100c0e288:     	str	q1, [sp, #0x230]
100c0e28c:     	add	w1, w23, #0x20
100c0e290:     	sxtw	x1, w1
100c0e294:     	ldr	q2, [x0, x1]
100c0e298:     	str	q2, [sp, #0x220]
100c0e29c:     	add	w1, w23, #0x30
100c0e2a0:     	sxtw	x1, w1
100c0e2a4:     	ldr	q3, [x0, x1]
100c0e2a8:     	str	q3, [sp, #0x210]
100c0e2ac:     	orr.16b	v16, v0, v1
100c0e2b0:     	orr.16b	v17, v2, v3
100c0e2b4:     	orr.16b	v16, v16, v17
100c0e2b8:     	umaxv.16b	b16, v16
100c0e2bc:     	umov.b	w0, v16[0]
100c0e2c0:     	cmp	w0, #0x80
100c0e2c4:     	b.lt	0x100c0e2f0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1070>
100c0e2c8:     	ldp	x0, x1, [x19]
100c0e2cc:     	mov	w2, w23
100c0e2d0:     	bl	0x1001f0d00 <_JsonSkim_JsonSkim_ProjectionUtf8__IsValidStringBlock>
100c0e2d4:     	cbnz	w0, 0x100c0e388 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1108>
100c0e2d8:     	ldrb	w0, [x19, #0x14]
100c0e2dc:     	cbz	w0, 0x100c0e708 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1488>
100c0e2e0:     	mov	w0, #0x1                ; =1
100c0e2e4:     	strb	w0, [x19, #0x15]
100c0e2e8:     	ldp	q1, q0, [sp, #0x230]
100c0e2ec:     	ldp	q3, q2, [sp, #0x210]
100c0e2f0:     	movi.16b	v8, #0x22
100c0e2f4:     	cmeq.16b	v16, v0, v8
100c0e2f8:     	movi.16b	v9, #0x5c
100c0e2fc:     	cmeq.16b	v17, v0, v9
100c0e300:     	orr.16b	v16, v16, v17
100c0e304:     	movi.16b	v10, #0x20
100c0e308:     	cmhi.16b	v17, v10, v0
100c0e30c:     	orr.16b	v16, v16, v17
100c0e310:     	cmeq.16b	v17, v1, v8
100c0e314:     	cmeq.16b	v18, v1, v9
100c0e318:     	orr.16b	v17, v17, v18
100c0e31c:     	cmhi.16b	v18, v10, v1
100c0e320:     	orr.16b	v17, v17, v18
100c0e324:     	cmeq.16b	v18, v2, v8
100c0e328:     	cmeq.16b	v19, v2, v9
100c0e32c:     	orr.16b	v18, v18, v19
100c0e330:     	cmhi.16b	v19, v10, v2
100c0e334:     	orr.16b	v18, v18, v19
100c0e338:     	cmeq.16b	v19, v3, v8
100c0e33c:     	cmeq.16b	v20, v3, v9
100c0e340:     	orr.16b	v19, v19, v20
100c0e344:     	cmhi.16b	v20, v10, v3
100c0e348:     	orr.16b	v19, v19, v20
100c0e34c:     	ldr	q20, 0x100c0ece0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a60>
100c0e350:     	and.16b	v16, v16, v20
100c0e354:     	and.16b	v17, v17, v20
100c0e358:     	addp.16b	v16, v16, v17
100c0e35c:     	and.16b	v17, v18, v20
100c0e360:     	and.16b	v18, v19, v20
100c0e364:     	addp.16b	v17, v17, v18
100c0e368:     	addp.16b	v16, v16, v17
100c0e36c:     	addp.16b	v16, v16, v16
100c0e370:     	mov.d	x0, v16[0]
100c0e374:     	str	x0, [x19, #0x28]
100c0e378:     	add	w0, w23, #0x40
100c0e37c:     	str	w0, [x19, #0x20]
100c0e380:     	mov	w24, wzr
100c0e384:     	b	0x100c0e0f4 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xe74>
100c0e388:     	ldp	q1, q0, [sp, #0x230]
100c0e38c:     	ldp	q3, q2, [sp, #0x210]
100c0e390:     	b	0x100c0e2f0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1070>
100c0e394:     	ldr	w0, [x19, #0x20]
100c0e398:     	str	w0, [sp, #0x258]
100c0e39c:     	b	0x100c0e0cc <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xe4c>
100c0e3a0:     	cmp	w20, #0x7d
100c0e3a4:     	b.ne	0x100c0eccc <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a4c>
100c0e3a8:     	ldr	w0, [x19, #0x18]
100c0e3ac:     	sub	w0, w0, #0x1
100c0e3b0:     	str	w0, [x19, #0x18]
100c0e3b4:     	b	0x100c0d384 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x104>
100c0e3b8:     	bl	0x100e58770 <_S_P_CoreLib_System_Runtime_CompilerServices_RuntimeHelpers__TryEnsureSufficientExecutionStack>
100c0e3bc:     	cbnz	w0, 0x100c0d318 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x98>
100c0e3c0:     	adrp	x0, 0x102b39000 <__ZTV67Boxed_System_Text_Json_System_Text_Json_JsonElement_ArrayEnumerator+0x20>
100c0e3c4:     	add	x0, x0, #0x218
100c0e3c8:     	bl	0x100096914 <_RhpNewFast>
100c0e3cc:     	mov	x19, x0
100c0e3d0:     	adrp	x1, 0x102784000 <___Str_InlineArrayAsReadOnlySpan+0x20>
100c0e3d4:     	add	x1, x1, #0xd58
100c0e3d8:     	bl	0x1010249f0 <_System_Text_Json_System_Text_Json_JsonException___ctor_2>
100c0e3dc:     	mov	x0, x19
100c0e3e0:     	bl	0x100096c64 <_RhpThrowEx>
100c0e3e4:     	brk	#0xf000
100c0e3e8:     	sub	w2, w1, #0x8
100c0e3ec:     	cmp	w0, w2
100c0e3f0:     	b.gt	0x100c0e458 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x11d8>
100c0e3f4:     	add	x2, sp, #0x3e0
100c0e3f8:     	ldp	x3, x17, [x19]
100c0e3fc:     	stp	x3, x17, [x2]
100c0e400:     	ldr	w2, [sp, #0x3e8]
100c0e404:     	sub	w2, w2, w0
100c0e408:     	mov	w3, w0
100c0e40c:     	add	x3, x3, w2, uxtw
100c0e410:     	ldr	w4, [sp, #0x3e8]
100c0e414:     	cmp	x3, x4
100c0e418:     	b.hi	0x100c0ecb8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a38>
100c0e41c:     	ldr	x3, [sp, #0x3e0]
100c0e420:     	mov	w4, w0
100c0e424:     	add	x3, x3, x4
100c0e428:     	cmp	w2, #0x8
100c0e42c:     	b.lt	0x100c0ecc0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a40>
100c0e430:     	ldr	x2, [x3]
100c0e434:     	eor	x2, x2, #0x2020202020202020
100c0e438:     	rbit	x2, x2
100c0e43c:     	clz	x2, x2
100c0e440:     	add	w0, w0, w2, asr #3
100c0e444:     	b	0x100c0e488 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1208>
100c0e448:     	sub	w3, w2, #0x9
100c0e44c:     	cmp	w3, #0x1
100c0e450:     	ccmp	w2, #0xd, #0x4, hi
100c0e454:     	b.ne	0x100c0e494 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1214>
100c0e458:     	add	w0, w0, #0x1
100c0e45c:     	b	0x100c0e488 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1208>
100c0e460:     	ldr	w2, [x19, #0x8]
100c0e464:     	cmp	w0, w2
100c0e468:     	b.ge	0x100c0e494 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1214>
100c0e46c:     	cmp	w0, w1
100c0e470:     	b.hs	0x100c0ecd8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a58>
100c0e474:     	ldr	x2, [x19]
100c0e478:     	ldrb	w2, [x2, w0, uxtw #0]
100c0e47c:     	cmp	w2, #0x20
100c0e480:     	b.ne	0x100c0e448 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x11c8>
100c0e484:     	b	0x100c0e3e8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1168>
100c0e488:     	ldr	w2, [x19, #0x8]
100c0e48c:     	cmp	w0, w2
100c0e490:     	b.lt	0x100c0e46c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x11ec>
100c0e494:     	str	w0, [x19, #0x1c]
100c0e498:     	b	0x100c0d34c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xcc>
100c0e49c:     	add	w2, w2, #0x1
100c0e4a0:     	b	0x100c0d4f8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x278>
100c0e4a4:     	cmp	w22, #0x20
100c0e4a8:     	b.ge	0x100c0d790 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x510>
100c0e4ac:     	ldr	w0, [sp, #0x398]
100c0e4b0:     	sub	w0, w0, #0x1
100c0e4b4:     	str	w0, [x19, #0x1c]
100c0e4b8:     	mov	x0, x19
100c0e4bc:     	bl	0x1001ed5e0 <_JsonSkim_JsonSkim_ProjectionReader__Fail>
100c0e4c0:     	b	0x100c0d790 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x510>
100c0e4c4:     	ldr	w0, [sp, #0x398]
100c0e4c8:     	str	w0, [x19, #0x1c]
100c0e4cc:     	mov	x0, x19
100c0e4d0:     	bl	0x1001ed5e0 <_JsonSkim_JsonSkim_ProjectionReader__Fail>
100c0e4d4:     	mov	x20, xzr
100c0e4d8:     	mov	w22, wzr
100c0e4dc:     	b	0x100c0d83c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x5bc>
100c0e4e0:     	ldr	x4, [x19]
100c0e4e4:     	add	w5, w0, #0x2
100c0e4e8:     	ldrb	w4, [x4, w5, uxtw #0]
100c0e4ec:     	cmp	w4, #0x20
100c0e4f0:     	b.le	0x100c0d87c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x5fc>
100c0e4f4:     	add	w1, w0, #0x2
100c0e4f8:     	str	w1, [x19, #0x1c]
100c0e4fc:     	b	0x100c0d520 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x2a0>
100c0e500:     	ldr	w0, [x19, #0x1c]
100c0e504:     	cmp	w0, w1
100c0e508:     	b.hs	0x100c0e524 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x12a4>
100c0e50c:     	cmp	w0, w1
100c0e510:     	b.hs	0x100c0ecd8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a58>
100c0e514:     	ldr	x2, [x19]
100c0e518:     	ldrb	w2, [x2, w0, uxtw #0]
100c0e51c:     	cmp	w2, #0x20
100c0e520:     	b.le	0x100c0e5d0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1350>
100c0e524:     	mov	x0, x19
100c0e528:     	mov	w1, #0x3a               ; =58
100c0e52c:     	bl	0x1001ed860 <_JsonSkim_JsonSkim_ProjectionReader__Consume>
100c0e530:     	cbnz	w0, 0x100c0e5e8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1368>
100c0e534:     	b	0x100c0e5e0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1360>
100c0e538:     	cmp	w0, w1
100c0e53c:     	b.hs	0x100c0ecd8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a58>
100c0e540:     	ldr	x2, [x19]
100c0e544:     	ldrb	w2, [x2, w0, uxtw #0]
100c0e548:     	cmp	w2, #0x20
100c0e54c:     	b.ne	0x100c0e5b0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1330>
100c0e550:     	sub	w2, w1, #0x8
100c0e554:     	cmp	w0, w2
100c0e558:     	b.gt	0x100c0e5c0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1340>
100c0e55c:     	add	x2, sp, #0x340
100c0e560:     	ldp	x3, x17, [x19]
100c0e564:     	stp	x3, x17, [x2]
100c0e568:     	ldr	w2, [sp, #0x348]
100c0e56c:     	sub	w2, w2, w0
100c0e570:     	mov	w3, w0
100c0e574:     	add	x3, x3, w2, uxtw
100c0e578:     	ldr	w4, [sp, #0x348]
100c0e57c:     	cmp	x3, x4
100c0e580:     	b.hi	0x100c0ecb8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a38>
100c0e584:     	ldr	x3, [sp, #0x340]
100c0e588:     	mov	w4, w0
100c0e58c:     	add	x3, x3, x4
100c0e590:     	cmp	w2, #0x8
100c0e594:     	b.lt	0x100c0ecc0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a40>
100c0e598:     	ldr	x2, [x3]
100c0e59c:     	eor	x2, x2, #0x2020202020202020
100c0e5a0:     	rbit	x2, x2
100c0e5a4:     	clz	x2, x2
100c0e5a8:     	add	w0, w0, w2, asr #3
100c0e5ac:     	b	0x100c0e5d0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1350>
100c0e5b0:     	sub	w3, w2, #0x9
100c0e5b4:     	cmp	w3, #0x1
100c0e5b8:     	ccmp	w2, #0xd, #0x4, hi
100c0e5bc:     	b.ne	0x100c0e5c8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1348>
100c0e5c0:     	add	w0, w0, #0x1
100c0e5c4:     	b	0x100c0e5d0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1350>
100c0e5c8:     	str	w0, [x19, #0x1c]
100c0e5cc:     	b	0x100c0e524 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x12a4>
100c0e5d0:     	ldr	w2, [x19, #0x8]
100c0e5d4:     	cmp	w0, w2
100c0e5d8:     	b.lt	0x100c0e538 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x12b8>
100c0e5dc:     	b	0x100c0e5c8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1348>
100c0e5e0:     	mov	x0, x19
100c0e5e4:     	bl	0x1001ed5e0 <_JsonSkim_JsonSkim_ProjectionReader__Fail>
100c0e5e8:     	ldr	w0, [x19, #0x1c]
100c0e5ec:     	ldr	w1, [x19, #0x8]
100c0e5f0:     	cmp	w0, w1
100c0e5f4:     	b.hs	0x100c0d520 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x2a0>
100c0e5f8:     	ldr	w1, [x19, #0x8]
100c0e5fc:     	cmp	w0, w1
100c0e600:     	b.hs	0x100c0ecd8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a58>
100c0e604:     	ldr	x1, [x19]
100c0e608:     	ldrb	w1, [x1, w0, uxtw #0]
100c0e60c:     	cmp	w1, #0x20
100c0e610:     	b.le	0x100c0e6b8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1438>
100c0e614:     	b	0x100c0d520 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x2a0>
100c0e618:     	ldr	w1, [x19, #0x8]
100c0e61c:     	cmp	w0, w1
100c0e620:     	b.hs	0x100c0ecd8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a58>
100c0e624:     	ldr	x1, [x19]
100c0e628:     	ldrb	w1, [x1, w0, uxtw #0]
100c0e62c:     	cmp	w1, #0x20
100c0e630:     	b.ne	0x100c0e698 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1418>
100c0e634:     	ldr	w1, [x19, #0x8]
100c0e638:     	sub	w1, w1, #0x8
100c0e63c:     	cmp	w0, w1
100c0e640:     	b.gt	0x100c0e6a8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1428>
100c0e644:     	add	x1, sp, #0x330
100c0e648:     	ldp	x2, x17, [x19]
100c0e64c:     	stp	x2, x17, [x1]
100c0e650:     	ldr	w1, [sp, #0x338]
100c0e654:     	sub	w1, w1, w0
100c0e658:     	mov	w2, w0
100c0e65c:     	add	x2, x2, w1, uxtw
100c0e660:     	ldr	w3, [sp, #0x338]
100c0e664:     	cmp	x2, x3
100c0e668:     	b.hi	0x100c0ecb8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a38>
100c0e66c:     	ldr	x2, [sp, #0x330]
100c0e670:     	mov	w3, w0
100c0e674:     	add	x2, x2, x3
100c0e678:     	cmp	w1, #0x8
100c0e67c:     	b.lt	0x100c0ecc0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a40>
100c0e680:     	ldr	x1, [x2]
100c0e684:     	eor	x1, x1, #0x2020202020202020
100c0e688:     	rbit	x1, x1
100c0e68c:     	clz	x1, x1
100c0e690:     	add	w0, w0, w1, asr #3
100c0e694:     	b	0x100c0e6b8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1438>
100c0e698:     	sub	w2, w1, #0x9
100c0e69c:     	cmp	w2, #0x1
100c0e6a0:     	ccmp	w1, #0xd, #0x4, hi
100c0e6a4:     	b.ne	0x100c0e6b0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1430>
100c0e6a8:     	add	w0, w0, #0x1
100c0e6ac:     	b	0x100c0e6b8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1438>
100c0e6b0:     	str	w0, [x19, #0x1c]
100c0e6b4:     	b	0x100c0d520 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x2a0>
100c0e6b8:     	ldr	w1, [x19, #0x8]
100c0e6bc:     	cmp	w0, w1
100c0e6c0:     	b.lt	0x100c0e618 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1398>
100c0e6c4:     	b	0x100c0e6b0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1430>
100c0e6c8:     	mov	x0, x20
100c0e6cc:     	mov	w1, w22
100c0e6d0:     	adrp	x2, 0x101c34000 <_g_compilerEmbeddedKnobsBlob_key_22+0xc>
100c0e6d4:     	add	x2, x2, #0x2d0
100c0e6d8:     	mov	w3, #0x7                ; =7
100c0e6dc:     	bl	0x1001ede80 <_JsonSkim_JsonSkim_ProjectionReader__NameEquals>
100c0e6e0:     	asr	w23, w0, #0
100c0e6e4:     	b	0x100c0d530 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x2b0>
100c0e6e8:     	ldr	w0, [x19, #0x1c]
100c0e6ec:     	add	w0, w0, #0x4
100c0e6f0:     	str	w0, [x19, #0x1c]
100c0e6f4:     	mov	x20, xzr
100c0e6f8:     	b	0x100c0e254 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xfd4>
100c0e6fc:     	mov	x0, x19
100c0e700:     	bl	0x1001ed5e0 <_JsonSkim_JsonSkim_ProjectionReader__Fail>
100c0e704:     	b	0x100c0e0c4 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xe44>
100c0e708:     	mov	x0, x19
100c0e70c:     	bl	0x1001ed5e0 <_JsonSkim_JsonSkim_ProjectionReader__Fail>
100c0e710:     	b	0x100c0e2e0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1060>
100c0e714:     	cmp	w23, #0x5c
100c0e718:     	b.ne	0x100c0e738 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x14b8>
100c0e71c:     	mov	w21, #0x1               ; =1
100c0e720:     	ldp	x0, x1, [x19]
100c0e724:     	add	x2, sp, #0x258
100c0e728:     	add	x3, sp, #0x250
100c0e72c:     	bl	0x1001edbd0 <_JsonSkim_JsonSkim_ProjectionReader__TryReadEscape>
100c0e730:     	cbz	w0, 0x100c0e740 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x14c0>
100c0e734:     	b	0x100c0e0cc <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xe4c>
100c0e738:     	cmp	w23, #0x20
100c0e73c:     	b.ge	0x100c0e0cc <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xe4c>
100c0e740:     	ldr	w0, [sp, #0x258]
100c0e744:     	sub	w0, w0, #0x1
100c0e748:     	str	w0, [x19, #0x1c]
100c0e74c:     	mov	x0, x19
100c0e750:     	bl	0x1001ed5e0 <_JsonSkim_JsonSkim_ProjectionReader__Fail>
100c0e754:     	b	0x100c0e0cc <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xe4c>
100c0e758:     	ldr	w0, [sp, #0x258]
100c0e75c:     	str	w0, [x19, #0x1c]
100c0e760:     	mov	x0, x19
100c0e764:     	bl	0x1001ed5e0 <_JsonSkim_JsonSkim_ProjectionReader__Fail>
100c0e768:     	mov	x22, xzr
100c0e76c:     	mov	w23, wzr
100c0e770:     	b	0x100c0e178 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xef8>
100c0e774:     	bl	0x100007870 <___GetGCStaticBase_S_P_CoreLib_System_Text_UTF8Encoding>
100c0e778:     	b	0x100c0e18c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xf0c>
100c0e77c:     	mov	x22, #0x1               ; =1
100c0e780:     	b	0x100c0e1a4 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xf24>
100c0e784:     	mov	x0, x20
100c0e788:     	mov	x1, x22
100c0e78c:     	mov	w2, w23
100c0e790:     	bl	0x100e1db40 <_S_P_CoreLib_System_Text_Encoding__GetCharCountWithFallback>
100c0e794:     	add	w21, w0, w21
100c0e798:     	tbz	w21, #0x1f, 0x100c0e1d4 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xf54>
100c0e79c:     	b	0x100c0ec90 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a10>
100c0e7a0:     	adrp	x24, 0x10271c000 <__ZN9libunwind13DwarfFDECacheINS_17LocalAddressSpaceEE14_initialBufferE+0x3b8>
100c0e7a4:     	add	x24, x24, #0x7b8
100c0e7a8:     	b	0x100c0e248 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xfc8>
100c0e7ac:     	mov	x0, x20
100c0e7b0:     	mov	x1, x22
100c0e7b4:     	mov	w2, w23
100c0e7b8:     	mov	x3, x25
100c0e7bc:     	mov	w4, w21
100c0e7c0:     	mov	w7, #0x1                ; =1
100c0e7c4:     	bl	0x100e1df70 <_S_P_CoreLib_System_Text_Encoding__GetCharsWithFallback>
100c0e7c8:     	b	0x100c0e244 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xfc4>
100c0e7cc:     	ldr	x1, [x19]
100c0e7d0:     	ldr	w2, [x19, #0x8]
100c0e7d4:     	ldr	w0, [x19, #0x1c]
100c0e7d8:     	sub	w0, w0, w20
100c0e7dc:     	mov	w3, w20
100c0e7e0:     	add	x3, x3, w0, uxtw
100c0e7e4:     	cmp	x3, w2, uxtw
100c0e7e8:     	b.hi	0x100c0ecb8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a38>
100c0e7ec:     	mov	w2, w20
100c0e7f0:     	add	x1, x1, x2
100c0e7f4:     	mov	w2, w0
100c0e7f8:     	add	x0, sp, #0x260
100c0e7fc:     	mov	x3, xzr
100c0e800:     	bl	0x101026390 <_System_Text_Json_System_Text_Json_Utf8JsonReader___ctor_0>
100c0e804:     	add	x0, sp, #0x260
100c0e808:     	bl	0x1010263e0 <_System_Text_Json_System_Text_Json_Utf8JsonReader__Read>
100c0e80c:     	add	x0, sp, #0x260
100c0e810:     	bl	0x10102ff50 <_System_Text_Json_System_Text_Json_Utf8JsonReader__GetString>
100c0e814:     	mov	x20, x0
100c0e818:     	b	0x100c0e254 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xfd4>
100c0e81c:     	mov	x0, x20
100c0e820:     	mov	w1, w22
100c0e824:     	adrp	x2, 0x101c34000 <_g_compilerEmbeddedKnobsBlob_key_22+0xc>
100c0e828:     	add	x2, x2, #0x300
100c0e82c:     	mov	w3, #0xc                ; =12
100c0e830:     	bl	0x1001ede80 <_JsonSkim_JsonSkim_ProjectionReader__NameEquals>
100c0e834:     	asr	w21, w0, #0
100c0e838:     	b	0x100c0d544 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x2c4>
100c0e83c:     	ldr	w0, [x19, #0x1c]
100c0e840:     	add	w0, w0, #0x4
100c0e844:     	str	w0, [x19, #0x1c]
100c0e848:     	mov	w0, #0x1                ; =1
100c0e84c:     	b	0x100c0dcf0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xa70>
100c0e850:     	mov	x0, x19
100c0e854:     	bl	0x1001ed5e0 <_JsonSkim_JsonSkim_ProjectionReader__Fail>
100c0e858:     	b	0x100c0dd54 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xad4>
100c0e85c:     	ldrb	w0, [x19, #0x14]
100c0e860:     	cbnz	w0, 0x100c0e86c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x15ec>
100c0e864:     	mov	x0, x19
100c0e868:     	bl	0x1001ed5e0 <_JsonSkim_JsonSkim_ProjectionReader__Fail>
100c0e86c:     	mov	w0, #0x1                ; =1
100c0e870:     	strb	w0, [x19, #0x15]
100c0e874:     	ldp	q1, q0, [sp, #0xe0]
100c0e878:     	ldp	q3, q2, [sp, #0xc0]
100c0e87c:     	b	0x100c0df64 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xce4>
100c0e880:     	ldp	q1, q0, [sp, #0xe0]
100c0e884:     	ldp	q3, q2, [sp, #0xc0]
100c0e888:     	b	0x100c0df64 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xce4>
100c0e88c:     	cmp	w23, #0x5c
100c0e890:     	b.ne	0x100c0e8b0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1630>
100c0e894:     	mov	w21, #0x1               ; =1
100c0e898:     	ldp	x0, x1, [x19]
100c0e89c:     	add	x2, sp, #0x108
100c0e8a0:     	add	x3, sp, #0x100
100c0e8a4:     	bl	0x1001edbd0 <_JsonSkim_JsonSkim_ProjectionReader__TryReadEscape>
100c0e8a8:     	cbz	w0, 0x100c0e8b8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1638>
100c0e8ac:     	b	0x100c0dd5c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xadc>
100c0e8b0:     	cmp	w23, #0x20
100c0e8b4:     	b.ge	0x100c0dd5c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xadc>
100c0e8b8:     	ldr	w0, [sp, #0x108]
100c0e8bc:     	sub	w0, w0, #0x1
100c0e8c0:     	str	w0, [x19, #0x1c]
100c0e8c4:     	mov	x0, x19
100c0e8c8:     	bl	0x1001ed5e0 <_JsonSkim_JsonSkim_ProjectionReader__Fail>
100c0e8cc:     	b	0x100c0dd5c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xadc>
100c0e8d0:     	ldr	w0, [sp, #0x108]
100c0e8d4:     	str	w0, [x19, #0x1c]
100c0e8d8:     	mov	x0, x19
100c0e8dc:     	bl	0x1001ed5e0 <_JsonSkim_JsonSkim_ProjectionReader__Fail>
100c0e8e0:     	mov	x22, xzr
100c0e8e4:     	mov	w23, wzr
100c0e8e8:     	b	0x100c0de08 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xb88>
100c0e8ec:     	bl	0x100007870 <___GetGCStaticBase_S_P_CoreLib_System_Text_UTF8Encoding>
100c0e8f0:     	b	0x100c0de1c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xb9c>
100c0e8f4:     	mov	x22, #0x1               ; =1
100c0e8f8:     	b	0x100c0de34 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xbb4>
100c0e8fc:     	mov	x0, x20
100c0e900:     	mov	x1, x22
100c0e904:     	mov	w2, w23
100c0e908:     	bl	0x100e1db40 <_S_P_CoreLib_System_Text_Encoding__GetCharCountWithFallback>
100c0e90c:     	add	w21, w0, w21
100c0e910:     	tbz	w21, #0x1f, 0x100c0de64 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xbe4>
100c0e914:     	b	0x100c0ec90 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a10>
100c0e918:     	adrp	x24, 0x10271c000 <__ZN9libunwind13DwarfFDECacheINS_17LocalAddressSpaceEE14_initialBufferE+0x3b8>
100c0e91c:     	add	x24, x24, #0x7b8
100c0e920:     	b	0x100c0ded8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xc58>
100c0e924:     	mov	x0, x20
100c0e928:     	mov	x1, x22
100c0e92c:     	mov	w2, w23
100c0e930:     	mov	x3, x25
100c0e934:     	mov	w4, w21
100c0e938:     	mov	w7, #0x1                ; =1
100c0e93c:     	bl	0x100e1df70 <_S_P_CoreLib_System_Text_Encoding__GetCharsWithFallback>
100c0e940:     	b	0x100c0ded4 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xc54>
100c0e944:     	ldr	x1, [x19]
100c0e948:     	ldr	w2, [x19, #0x8]
100c0e94c:     	ldr	w0, [x19, #0x1c]
100c0e950:     	sub	w0, w0, w20
100c0e954:     	mov	w3, w20
100c0e958:     	add	x3, x3, w0, uxtw
100c0e95c:     	cmp	x3, w2, uxtw
100c0e960:     	b.hi	0x100c0ecb8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a38>
100c0e964:     	mov	w2, w20
100c0e968:     	add	x1, x1, x2
100c0e96c:     	mov	w2, w0
100c0e970:     	add	x0, sp, #0x110
100c0e974:     	mov	x3, xzr
100c0e978:     	bl	0x101026390 <_System_Text_Json_System_Text_Json_Utf8JsonReader___ctor_0>
100c0e97c:     	add	x0, sp, #0x110
100c0e980:     	bl	0x1010263e0 <_System_Text_Json_System_Text_Json_Utf8JsonReader__Read>
100c0e984:     	add	x0, sp, #0x110
100c0e988:     	bl	0x10102ff50 <_System_Text_Json_System_Text_Json_Utf8JsonReader__GetString>
100c0e98c:     	mov	x24, x0
100c0e990:     	b	0x100c0dedc <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xc5c>
100c0e994:     	mov	x24, xzr
100c0e998:     	b	0x100c0dedc <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xc5c>
100c0e99c:     	sub	w2, w1, #0x8
100c0e9a0:     	cmp	w0, w2
100c0e9a4:     	b.gt	0x100c0ea08 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1788>
100c0e9a8:     	ldp	x2, x3, [x19]
100c0e9ac:     	stp	x2, x3, [sp, #0x80]
100c0e9b0:     	ldr	w2, [sp, #0x88]
100c0e9b4:     	sub	w2, w2, w0
100c0e9b8:     	mov	w3, w0
100c0e9bc:     	add	x3, x3, w2, uxtw
100c0e9c0:     	ldr	w4, [sp, #0x88]
100c0e9c4:     	cmp	x3, x4
100c0e9c8:     	b.hi	0x100c0ecb8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a38>
100c0e9cc:     	ldr	x3, [sp, #0x80]
100c0e9d0:     	mov	w4, w0
100c0e9d4:     	add	x3, x3, x4
100c0e9d8:     	cmp	w2, #0x8
100c0e9dc:     	b.lt	0x100c0ecc0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a40>
100c0e9e0:     	ldr	x2, [x3]
100c0e9e4:     	eor	x2, x2, #0x2020202020202020
100c0e9e8:     	rbit	x2, x2
100c0e9ec:     	clz	x2, x2
100c0e9f0:     	add	w0, w0, w2, asr #3
100c0e9f4:     	b	0x100c0ea38 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x17b8>
100c0e9f8:     	sub	w3, w2, #0x9
100c0e9fc:     	cmp	w3, #0x1
100c0ea00:     	ccmp	w2, #0xd, #0x4, hi
100c0ea04:     	b.ne	0x100c0ea44 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x17c4>
100c0ea08:     	add	w0, w0, #0x1
100c0ea0c:     	b	0x100c0ea38 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x17b8>
100c0ea10:     	ldr	w2, [x19, #0x8]
100c0ea14:     	cmp	w0, w2
100c0ea18:     	b.ge	0x100c0ea44 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x17c4>
100c0ea1c:     	cmp	w0, w1
100c0ea20:     	b.hs	0x100c0ecd8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a58>
100c0ea24:     	ldr	x2, [x19]
100c0ea28:     	ldrb	w2, [x2, w0, uxtw #0]
100c0ea2c:     	cmp	w2, #0x20
100c0ea30:     	b.ne	0x100c0e9f8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1778>
100c0ea34:     	b	0x100c0e99c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x171c>
100c0ea38:     	ldr	w2, [x19, #0x8]
100c0ea3c:     	cmp	w0, w2
100c0ea40:     	b.lt	0x100c0ea1c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x179c>
100c0ea44:     	str	w0, [x19, #0x1c]
100c0ea48:     	b	0x100c0d570 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x2f0>
100c0ea4c:     	mov	x0, x19
100c0ea50:     	bl	0x1001ed5e0 <_JsonSkim_JsonSkim_ProjectionReader__Fail>
100c0ea54:     	b	0x100c0d580 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x300>
100c0ea58:     	mov	x0, x19
100c0ea5c:     	bl	0x1001ef060 <_JsonSkim_JsonSkim_ProjectionReader__SkipOrReuseContainer>
100c0ea60:     	b	0x100c0d3cc <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x14c>
100c0ea64:     	cmp	w20, #0x2d
100c0ea68:     	b.eq	0x100c0ead4 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1854>
100c0ea6c:     	b	0x100c0eac8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1848>
100c0ea70:     	ldp	x0, x1, [x19]
100c0ea74:     	stp	x0, x1, [sp, #0x70]
100c0ea78:     	ldr	w0, [x19, #0x1c]
100c0ea7c:     	ldr	w1, [sp, #0x78]
100c0ea80:     	sub	w1, w1, w0
100c0ea84:     	mov	w2, w0
100c0ea88:     	add	x2, x2, w1, uxtw
100c0ea8c:     	ldr	w3, [sp, #0x78]
100c0ea90:     	cmp	x2, x3
100c0ea94:     	b.hi	0x100c0ecb8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a38>
100c0ea98:     	ldr	x2, [sp, #0x70]
100c0ea9c:     	mov	w0, w0
100c0eaa0:     	add	x0, x2, x0
100c0eaa4:     	cmp	w1, #0x4
100c0eaa8:     	b.lt	0x100c0eac8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1848>
100c0eaac:     	adrp	x1, 0x101c34000 <_g_compilerEmbeddedKnobsBlob_key_22+0xc>
100c0eab0:     	add	x1, x1, #0x2a0
100c0eab4:     	ldr	w0, [x0]
100c0eab8:     	ldr	w1, [x1]
100c0eabc:     	cmp	w0, w1
100c0eac0:     	cset	x0, eq
100c0eac4:     	cbnz	w0, 0x100c0dc88 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0xa08>
100c0eac8:     	mov	x0, x19
100c0eacc:     	bl	0x1001ed5e0 <_JsonSkim_JsonSkim_ProjectionReader__Fail>
100c0ead0:     	b	0x100c0d3cc <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x14c>
100c0ead4:     	mov	x0, x19
100c0ead8:     	bl	0x1001f01a0 <_JsonSkim_JsonSkim_ProjectionReader__SkipNumberToken>
100c0eadc:     	b	0x100c0d3cc <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x14c>
100c0eae0:     	ldr	w1, [x19, #0x8]
100c0eae4:     	sub	w1, w1, #0x8
100c0eae8:     	cmp	w0, w1
100c0eaec:     	b.gt	0x100c0eb50 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x18d0>
100c0eaf0:     	ldp	x1, x2, [x19]
100c0eaf4:     	stp	x1, x2, [sp, #0x18]
100c0eaf8:     	ldr	w1, [sp, #0x20]
100c0eafc:     	sub	w1, w1, w0
100c0eb00:     	mov	w2, w0
100c0eb04:     	add	x2, x2, w1, uxtw
100c0eb08:     	ldr	w3, [sp, #0x20]
100c0eb0c:     	cmp	x2, x3
100c0eb10:     	b.hi	0x100c0ecb8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a38>
100c0eb14:     	ldr	x2, [sp, #0x18]
100c0eb18:     	mov	w3, w0
100c0eb1c:     	add	x2, x2, x3
100c0eb20:     	cmp	w1, #0x8
100c0eb24:     	b.lt	0x100c0ecc0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a40>
100c0eb28:     	ldr	x1, [x2]
100c0eb2c:     	eor	x1, x1, #0x2020202020202020
100c0eb30:     	rbit	x1, x1
100c0eb34:     	clz	x1, x1
100c0eb38:     	add	w0, w0, w1, asr #3
100c0eb3c:     	b	0x100c0eb84 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1904>
100c0eb40:     	sub	w2, w1, #0x9
100c0eb44:     	cmp	w2, #0x1
100c0eb48:     	ccmp	w1, #0xd, #0x4, hi
100c0eb4c:     	b.ne	0x100c0eb90 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1910>
100c0eb50:     	add	w0, w0, #0x1
100c0eb54:     	b	0x100c0eb84 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1904>
100c0eb58:     	ldr	w1, [x19, #0x8]
100c0eb5c:     	cmp	w0, w1
100c0eb60:     	b.ge	0x100c0eb90 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1910>
100c0eb64:     	ldr	w1, [x19, #0x8]
100c0eb68:     	cmp	w0, w1
100c0eb6c:     	b.hs	0x100c0ecd8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a58>
100c0eb70:     	ldr	x1, [x19]
100c0eb74:     	ldrb	w1, [x1, w0, uxtw #0]
100c0eb78:     	cmp	w1, #0x20
100c0eb7c:     	b.ne	0x100c0eb40 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x18c0>
100c0eb80:     	b	0x100c0eae0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1860>
100c0eb84:     	ldr	w1, [x19, #0x8]
100c0eb88:     	cmp	w0, w1
100c0eb8c:     	b.lt	0x100c0eb64 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x18e4>
100c0eb90:     	str	w0, [x19, #0x1c]
100c0eb94:     	b	0x100c0d3f8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x178>
100c0eb98:     	mov	x0, x19
100c0eb9c:     	bl	0x1001ed5e0 <_JsonSkim_JsonSkim_ProjectionReader__Fail>
100c0eba0:     	b	0x100c0d408 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x188>
100c0eba4:     	ldr	w1, [x19, #0x8]
100c0eba8:     	sub	w1, w1, #0x8
100c0ebac:     	cmp	w0, w1
100c0ebb0:     	b.gt	0x100c0ec18 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1998>
100c0ebb4:     	ldp	x1, x2, [x19]
100c0ebb8:     	stp	x1, x2, [sp, #0x8]
100c0ebbc:     	asr	w1, w0, #0
100c0ebc0:     	ldr	w2, [sp, #0x10]
100c0ebc4:     	sub	w2, w2, w1
100c0ebc8:     	mov	w1, w1
100c0ebcc:     	add	x1, x1, w2, uxtw
100c0ebd0:     	ldr	w3, [sp, #0x10]
100c0ebd4:     	cmp	x1, x3
100c0ebd8:     	b.hi	0x100c0ecb8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a38>
100c0ebdc:     	ldr	x1, [sp, #0x8]
100c0ebe0:     	mov	w3, w0
100c0ebe4:     	add	x1, x1, x3
100c0ebe8:     	cmp	w2, #0x8
100c0ebec:     	b.lt	0x100c0ecc0 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a40>
100c0ebf0:     	ldr	x1, [x1]
100c0ebf4:     	eor	x1, x1, #0x2020202020202020
100c0ebf8:     	rbit	x1, x1
100c0ebfc:     	clz	x1, x1
100c0ec00:     	add	w0, w0, w1, asr #3
100c0ec04:     	b	0x100c0ec4c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x19cc>
100c0ec08:     	sub	w2, w1, #0x9
100c0ec0c:     	cmp	w2, #0x1
100c0ec10:     	ccmp	w1, #0xd, #0x4, hi
100c0ec14:     	b.ne	0x100c0ec58 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x19d8>
100c0ec18:     	add	w0, w0, #0x1
100c0ec1c:     	b	0x100c0ec4c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x19cc>
100c0ec20:     	ldr	w1, [x19, #0x8]
100c0ec24:     	cmp	w0, w1
100c0ec28:     	b.ge	0x100c0ec58 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x19d8>
100c0ec2c:     	ldr	w1, [x19, #0x8]
100c0ec30:     	cmp	w0, w1
100c0ec34:     	b.hs	0x100c0ecd8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1a58>
100c0ec38:     	ldr	x1, [x19]
100c0ec3c:     	ldrb	w1, [x1, w0, uxtw #0]
100c0ec40:     	cmp	w1, #0x20
100c0ec44:     	b.ne	0x100c0ec08 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1988>
100c0ec48:     	b	0x100c0eba4 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1924>
100c0ec4c:     	ldr	w1, [x19, #0x8]
100c0ec50:     	cmp	w0, w1
100c0ec54:     	b.lt	0x100c0ec2c <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x19ac>
100c0ec58:     	str	w0, [x19, #0x1c]
100c0ec5c:     	b	0x100c0d460 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1e0>
100c0ec60:     	mov	w0, #0xe                ; =14
100c0ec64:     	mov	w1, #0x31               ; =49
100c0ec68:     	bl	0x100dbb4f0 <_S_P_CoreLib_System_ThrowHelper__ThrowArgumentNullException_1>
100c0ec6c:     	brk	#0xf000
100c0ec70:     	mov	w0, #0x10               ; =16
100c0ec74:     	mov	w1, #0xd                ; =13
100c0ec78:     	bl	0x100dbb580 <_S_P_CoreLib_System_ThrowHelper__ThrowArgumentOutOfRangeException_1>
100c0ec7c:     	brk	#0xf000
100c0ec80:     	mov	w0, #0xa                ; =10
100c0ec84:     	mov	w1, #0x31               ; =49
100c0ec88:     	bl	0x100dbb4f0 <_S_P_CoreLib_System_ThrowHelper__ThrowArgumentNullException_1>
100c0ec8c:     	brk	#0xf000
100c0ec90:     	bl	0x100e1ce10 <_S_P_CoreLib_System_Text_Encoding__ThrowConversionOverflow>
100c0ec94:     	brk	#0xf000
100c0ec98:     	mov	w0, #0xe                ; =14
100c0ec9c:     	mov	w1, #0x31               ; =49
100c0eca0:     	bl	0x100dbb4f0 <_S_P_CoreLib_System_ThrowHelper__ThrowArgumentNullException_1>
100c0eca4:     	brk	#0xf000
100c0eca8:     	mov	w0, #0x10               ; =16
100c0ecac:     	mov	w1, #0xd                ; =13
100c0ecb0:     	bl	0x100dbb580 <_S_P_CoreLib_System_ThrowHelper__ThrowArgumentOutOfRangeException_1>
100c0ecb4:     	brk	#0xf000
100c0ecb8:     	bl	0x100dbafc0 <_S_P_CoreLib_System_ThrowHelper__ThrowArgumentOutOfRangeException>
100c0ecbc:     	brk	#0xf000
100c0ecc0:     	mov	w0, #0x28               ; =40
100c0ecc4:     	bl	0x100dbb540 <_S_P_CoreLib_System_ThrowHelper__ThrowArgumentOutOfRangeException_0>
100c0ecc8:     	brk	#0xf000
100c0eccc:     	mov	x0, x19
100c0ecd0:     	bl	0x1001ed5e0 <_JsonSkim_JsonSkim_ProjectionReader__Fail>
100c0ecd4:     	b	0x100c0e3a8 <_PublicFixtures_PublicFixtureStudy_SkimContext____SimdJsonRead6+0x1128>
100c0ecd8:     	bl	0x100e8fe40 <_S_P_CoreLib_Internal_Runtime_CompilerHelpers_ThrowHelpers__ThrowIndexOutOfRangeException>
100c0ecdc:     	brk	#0xf000
100c0ece0:     	stxrb	w4, w1, [x16]
100c0ece4:     	<unknown>
100c0ece8:     	stxrb	w4, w1, [x16]
100c0ecec:     	<unknown>
