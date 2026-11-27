; Assembly listing for method IsraelLot.SimdJson.ProjectionReader:ReadRawString(byref):System.ReadOnlySpan`1[byte]:this (FullOpts)
; Emitting BLENDED_CODE for generic ARM64 on Apple
; FullOpts code
; optimized code
; fp based frame
; fully interruptible
; No PGO data
; 1 inlinees with PGO data; 6 single block inlinees; 3 inlinees without PGO data

G_M000_IG01:                ;; offset=0x0000
            stp     fp, lr, [sp, #-0x90]!
            stp     d8, d9, [sp, #0x28]
            stp     d10, d11, [sp, #0x38]
            stp     d12, d13, [sp, #0x48]
            stp     d14, d15, [sp, #0x58]
            stp     x19, x20, [sp, #0x68]
            stp     x21, x22, [sp, #0x78]
            str     x23, [sp, #0x88]
            mov     fp, sp
            stp     xzr, xzr, [fp, #0x18]
            mov     x19, x0
            mov     x20, x1
 
G_M000_IG02:                ;; offset=0x0030
            strb    wzr, [x20]
            ldr     w0, [x19, #0x18]
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bhs     G_M000_IG04
 
G_M000_IG03:                ;; offset=0x0044
            sxtw    w1, w0
            ldr     x2, [x19]
            ldrb    w1, [x2, w1, UXTW #2]
            cmp     w1, #34
            bne     G_M000_IG04
            add     w0, w0, #1
            str     w0, [x19, #0x18]
            b       G_M000_IG05
 
G_M000_IG04:                ;; offset=0x0064
            mov     x0, x19
            movz    x1, #0x63B8
            movk    x1, #0x86D LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
 
G_M000_IG05:                ;; offset=0x007C
            ldr     w21, [x19, #0x18]
            str     w21, [fp, #0x20]
            b       G_M000_IG08
 
G_M000_IG06:                ;; offset=0x0088
            cmp     w0, #32
            bge     G_M000_IG08
 
G_M000_IG07:                ;; offset=0x0090
            ldr     w0, [fp, #0x20]
            sub     w0, w0, #1
            str     w0, [x19, #0x18]
            mov     x0, x19
            movz    x1, #0x63B8
            movk    x1, #0x86D LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
 
G_M000_IG08:                ;; offset=0x00B4
            ldr     w0, [fp, #0x20]
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bge     G_M000_IG18
 
G_M000_IG09:                ;; offset=0x00C4
            ldr     w22, [fp, #0x20]
            ldr     w0, [x19, #0x1C]
            sub     w0, w22, w0
            add     w23, w0, #64
            cmp     w23, #64
            blo     G_M000_IG12
 
G_M000_IG10:                ;; offset=0x00DC
            ldr     w0, [x19, #0x08]
            sub     w0, w0, #64
            cmp     w22, w0
            bgt     G_M000_IG12
            ldr     x0, [x19]
            sxtw    x1, w22
            ldr     q8, [x0, x1]
            add     w1, w22, #16
            sxtw    x1, w1
            ldr     q9, [x0, x1]
            add     w1, w22, #32
            sxtw    x1, w1
            ldr     q10, [x0, x1]
            add     w1, w22, #48
            sxtw    x1, w1
            ldr     q11, [x0, x1]
            orr     v0.16b, v8.16b, v9.16b
            orr     v1.16b, v10.16b, v11.16b
            orr     v0.16b, v0.16b, v1.16b
            umaxv   b0, v0.16b
            umov    w0, v0.b[0]
            cmp     w0, #128
            blt     G_M000_IG11
            ldp     x0, x1, [x19]
            mov     w2, w22
            mov     v0.16b, v8.16b
            mov     v1.16b, v9.16b
            mov     v2.16b, v10.16b
            mov     v3.16b, v11.16b
            movz    x3, #0x6550
            movk    x3, #0x86D LSL #16
            movk    x3, #1 LSL #32
            ldr     x3, [x3]
            mov     v12.d[0], v8.d[1]
            mov     v13.d[0], v9.d[1]
            mov     v14.d[0], v10.d[1]
            mov     v15.d[0], v11.d[1]
            blr     x3
            mov     v8.d[1], v12.d[0]
            mov     v9.d[1], v13.d[0]
            mov     v10.d[1], v14.d[0]
            mov     v11.d[1], v15.d[0]
            cbnz    w0, G_M000_IG11
            mov     x0, x19
            movz    x1, #0x63B8
            movk    x1, #0x86D LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            mov     v12.d[0], v8.d[1]
            mov     v13.d[0], v9.d[1]
            mov     v14.d[0], v10.d[1]
            mov     v15.d[0], v11.d[1]
            blr     x1
            mov     v8.d[1], v12.d[0]
            mov     v9.d[1], v13.d[0]
            mov     v10.d[1], v14.d[0]
            mov     v11.d[1], v15.d[0]
 
G_M000_IG11:                ;; offset=0x01C0
            movi    v16.16b, #0x22
            cmeq    v17.16b, v8.16b, v16.16b
            movi    v18.16b, #0x5C
            cmeq    v19.16b, v8.16b, v18.16b
            orr     v17.16b, v17.16b, v19.16b
            movi    v19.16b, #0x20
            cmhi    v20.16b, v19.16b, v8.16b
            orr     v17.16b, v17.16b, v20.16b
            cmeq    v20.16b, v9.16b, v16.16b
            cmeq    v21.16b, v9.16b, v18.16b
            orr     v20.16b, v20.16b, v21.16b
            cmhi    v21.16b, v19.16b, v9.16b
            orr     v20.16b, v20.16b, v21.16b
            cmeq    v21.16b, v10.16b, v16.16b
            cmeq    v22.16b, v10.16b, v18.16b
            orr     v21.16b, v21.16b, v22.16b
            cmhi    v22.16b, v19.16b, v10.16b
            orr     v21.16b, v21.16b, v22.16b
            cmeq    v16.16b, v11.16b, v16.16b
            cmeq    v18.16b, v11.16b, v18.16b
            orr     v16.16b, v16.16b, v18.16b
            cmhi    v18.16b, v19.16b, v11.16b
            orr     v16.16b, v16.16b, v18.16b
            ldr     q18, [@RWD00]
            and     v17.16b, v17.16b, v18.16b
            and     v19.16b, v20.16b, v18.16b
            addp    v17.16b, v17.16b, v19.16b
            and     v19.16b, v21.16b, v18.16b
            and     v16.16b, v16.16b, v18.16b
            addp    v16.16b, v19.16b, v16.16b
            addp    v16.16b, v17.16b, v16.16b
            addp    v16.16b, v16.16b, v16.16b
            umov    x0, v16.d[0]
            str     x0, [x19, #0x20]
            add     w0, w22, #64
            str     w0, [x19, #0x1C]
            mov     w23, wzr
 
G_M000_IG12:                ;; offset=0x0254
            ldr     x0, [x19, #0x20]
            lsr     x0, x0, x23
            cmp     w23, #64
            bhs     G_M000_IG14
            cbz     x0, G_M000_IG15
 
G_M000_IG13:                ;; offset=0x0268
            ldr     w1, [fp, #0x20]
            rbit    x0, x0
            clz     x0, x0
            add     w0, w1, w0
            str     w0, [fp, #0x20]
 
G_M000_IG14:                ;; offset=0x027C
            ldr     w0, [fp, #0x20]
            mov     w1, w0
            add     w1, w1, #1
            str     w1, [fp, #0x20]
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bhs     G_M000_IG21
            ldr     x1, [x19]
            ldrb    w0, [x1, w0, UXTW #2]
            cmp     w0, #34
            beq     G_M000_IG16
            cmp     w0, #92
            bne     G_M000_IG06
            mov     w0, #1
            strb    w0, [x20]
            ldp     x0, x1, [x19]
            add     x2, fp, #32
            add     x3, fp, #24
            movz    x4, #0x6868
            movk    x4, #0x86D LSL #16
            movk    x4, #1 LSL #32
            ldr     x4, [x4]
            blr     x4
            cbz     w0, G_M000_IG07
            b       G_M000_IG08
 
G_M000_IG15:                ;; offset=0x02E0
            ldr     w0, [x19, #0x1C]
            str     w0, [fp, #0x20]
            b       G_M000_IG08
 
G_M000_IG16:                ;; offset=0x02EC
            ldr     w0, [fp, #0x20]
            str     w0, [x19, #0x18]
            ldr     w0, [fp, #0x20]
            sub     w0, w0, w21
            sub     w1, w0, #1
            mov     w0, w21
            add     x0, x0, w1, UXTW
            ldr     w2, [x19, #0x08]
            cmp     x0, x2
            bhi     G_M000_IG20
            ldr     x0, [x19]
            mov     w2, w21
            add     x0, x0, x2
 
G_M000_IG17:                ;; offset=0x0320
            ldr     x23, [sp, #0x88]
            ldp     x21, x22, [sp, #0x78]
            ldp     x19, x20, [sp, #0x68]
            ldp     d14, d15, [sp, #0x58]
            ldp     d12, d13, [sp, #0x48]
            ldp     d10, d11, [sp, #0x38]
            ldp     d8, d9, [sp, #0x28]
            ldp     fp, lr, [sp], #0x90
            ret     lr
 
G_M000_IG18:                ;; offset=0x0344
            ldr     w0, [fp, #0x20]
            str     w0, [x19, #0x18]
            mov     x0, x19
            movz    x1, #0x63B8
            movk    x1, #0x86D LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
            mov     x0, xzr
            mov     w1, wzr
 
G_M000_IG19:                ;; offset=0x036C
            ldr     x23, [sp, #0x88]
            ldp     x21, x22, [sp, #0x78]
            ldp     x19, x20, [sp, #0x68]
            ldp     d14, d15, [sp, #0x58]
            ldp     d12, d13, [sp, #0x48]
            ldp     d10, d11, [sp, #0x38]
            ldp     d8, d9, [sp, #0x28]
            ldp     fp, lr, [sp], #0x90
            ret     lr
 
G_M000_IG20:                ;; offset=0x0390
            movz    x0, #0xC450
            movk    x0, #0x7A3 LSL #16
            movk    x0, #1 LSL #32
            ldr     x0, [x0]
            blr     x0
            brk     #0
 
G_M000_IG21:                ;; offset=0x03A8
            bl      CORINFO_HELP_RNGCHKFAIL
            brk     #0
 
RWD00  	dq	8040201008040201h, 8040201008040201h

; Total bytes of code 944
