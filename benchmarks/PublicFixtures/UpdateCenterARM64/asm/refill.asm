; Original refill in ProjectionReader.ReadRawString(out bool), Native AOT 10.0.3 macOS ARM64.
100069f0c:     	b.gt	0x10006a068 <_JsonSkim_JsonSkim_ProjectionReader__ReadRawString_0+0x228>
100069f10:     	ldr	x0, [x19]
100069f14:     	sxtw	x1, w22
100069f18:     	ldr	q8, [x0, x1]
100069f1c:     	add	w1, w22, #0x10
100069f20:     	sxtw	x1, w1
100069f24:     	ldr	q9, [x0, x1]
100069f28:     	add	w1, w22, #0x20
100069f2c:     	sxtw	x1, w1
100069f30:     	ldr	q10, [x0, x1]
100069f34:     	add	w1, w22, #0x30
100069f38:     	sxtw	x1, w1
100069f3c:     	ldr	q11, [x0, x1]
100069f40:     	orr.16b	v0, v8, v9

; Refill with one block base in ProjectionReader.ReadRawString(out bool), Native AOT 10.0.3 macOS ARM64.
100069f70:     	ldr	x0, [x19]
100069f74:     	sxtw	x1, w22
100069f78:     	add	x0, x0, x1
100069f7c:     	ldp	q8, q9, [x0]
100069f80:     	ldp	q10, q11, [x0, #0x20]
100069f84:     	orr.16b	v0, v8, v9
