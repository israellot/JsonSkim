; Assembly listing for method IsraelLot.SimdJson.ProjectionReader:ReadRawString(byref):System.ReadOnlySpan`1[byte]:this (FullOpts)
; Emitting BLENDED_CODE for generic ARM64 on Apple
; FullOpts code
; optimized code
; fp based frame
; fully interruptible
; No PGO data
; 1 inlinees with PGO data; 6 single block inlinees; 3 inlinees without PGO data

G_M000_IG01:                ;; offset=0x0000
            stp     fp, lr, [sp, #-0x50]!
            stp     x19, x20, [sp, #0x28]
            stp     x21, x22, [sp, #0x38]
            str     x23, [sp, #0x48]
            mov     fp, sp
            stp     xzr, xzr, [fp, #0x18]
            mov     x19, x0
            mov     x20, x1
 
G_M000_IG02:                ;; offset=0x0020
            strb    wzr, [x20]
            ldr     w0, [x19, #0x18]
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bhs     G_M000_IG04
 
G_M000_IG03:                ;; offset=0x0034
            sxtw    w1, w0
            ldr     x2, [x19]
            ldrb    w1, [x2, w1, UXTW #2]
            cmp     w1, #34
            bne     G_M000_IG04
            add     w0, w0, #1
            str     w0, [x19, #0x18]
            b       G_M000_IG05
 
G_M000_IG04:                ;; offset=0x0054
            mov     x0, x19
            movz    x1, #0x63B8
            movk    x1, #0xB25 LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
 
G_M000_IG05:                ;; offset=0x006C
            ldr     w21, [x19, #0x18]
            str     w21, [fp, #0x20]
            b       G_M000_IG08
 
G_M000_IG06:                ;; offset=0x0078
            cmp     w0, #32
            bge     G_M000_IG08
 
G_M000_IG07:                ;; offset=0x0080
            ldr     w0, [fp, #0x20]
            sub     w0, w0, #1
            str     w0, [x19, #0x18]
            mov     x0, x19
            movz    x1, #0x63B8
            movk    x1, #0xB25 LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
 
G_M000_IG08:                ;; offset=0x00A4
            ldr     w0, [fp, #0x20]
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bge     G_M000_IG18
 
G_M000_IG09:                ;; offset=0x00B4
            ldr     w22, [fp, #0x20]
            ldr     w0, [x19, #0x1C]
            sub     w0, w22, w0
            add     w23, w0, #64
            cmp     w23, #64
            blo     G_M000_IG12
 
G_M000_IG10:                ;; offset=0x00CC
            ldr     w0, [x19, #0x08]
            sub     w0, w0, #64
            cmp     w22, w0
            bgt     G_M000_IG12
            ldr     x0, [x19]
            mov     w1, w22
            add     x0, x0, x1
            ldp     q0, q1, [x0]
            ldp     q2, q3, [x0, #0x20]
            movi    v16.16b, #0x22
            cmeq    v17.16b, v0.16b, v16.16b
            movi    v18.16b, #0x5C
            cmeq    v19.16b, v0.16b, v18.16b
            orr     v17.16b, v17.16b, v19.16b
            movi    v19.16b, #0x20
            cmhi    v20.16b, v19.16b, v0.16b
            orr     v17.16b, v17.16b, v20.16b
            cmeq    v20.16b, v1.16b, v16.16b
            cmeq    v21.16b, v1.16b, v18.16b
            orr     v20.16b, v20.16b, v21.16b
            cmhi    v21.16b, v19.16b, v1.16b
            orr     v20.16b, v20.16b, v21.16b
            cmeq    v21.16b, v2.16b, v16.16b
            cmeq    v22.16b, v2.16b, v18.16b
            orr     v21.16b, v21.16b, v22.16b
            cmhi    v22.16b, v19.16b, v2.16b
            orr     v21.16b, v21.16b, v22.16b
            cmeq    v16.16b, v3.16b, v16.16b
            cmeq    v18.16b, v3.16b, v18.16b
            orr     v16.16b, v16.16b, v18.16b
            cmhi    v18.16b, v19.16b, v3.16b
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
            umov    x23, v16.d[0]
            orr     v16.16b, v0.16b, v1.16b
            orr     v17.16b, v2.16b, v3.16b
            orr     v16.16b, v16.16b, v17.16b
            umaxv   b16, v16.16b
            umov    w0, v16.b[0]
            cmp     w0, #128
            blt     G_M000_IG11
            ldp     x0, x1, [x19]
            mov     w2, w22
            movz    x3, #0x6568
            movk    x3, #0xB25 LSL #16
            movk    x3, #1 LSL #32
            ldr     x3, [x3]
            blr     x3
            cbnz    w0, G_M000_IG11
            mov     x0, x19
            movz    x1, #0x63B8
            movk    x1, #0xB25 LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
 
G_M000_IG11:                ;; offset=0x01C8
            str     x23, [x19, #0x20]
            add     w0, w22, #64
            str     w0, [x19, #0x1C]
            mov     w23, wzr
 
G_M000_IG12:                ;; offset=0x01D8
            ldr     x0, [x19, #0x20]
            lsr     x0, x0, x23
            cmp     w23, #64
            bhs     G_M000_IG14
            cbz     x0, G_M000_IG15
 
G_M000_IG13:                ;; offset=0x01EC
            ldr     w1, [fp, #0x20]
            rbit    x0, x0
            clz     x0, x0
            add     w0, w1, w0
            str     w0, [fp, #0x20]
 
G_M000_IG14:                ;; offset=0x0200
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
            movz    x4, #0x6880
            movk    x4, #0xB25 LSL #16
            movk    x4, #1 LSL #32
            ldr     x4, [x4]
            blr     x4
            cbz     w0, G_M000_IG07
            b       G_M000_IG08
 
G_M000_IG15:                ;; offset=0x0264
            ldr     w0, [x19, #0x1C]
            str     w0, [fp, #0x20]
            b       G_M000_IG08
 
G_M000_IG16:                ;; offset=0x0270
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
 
G_M000_IG17:                ;; offset=0x02A4
            ldr     x23, [sp, #0x48]
            ldp     x21, x22, [sp, #0x38]
            ldp     x19, x20, [sp, #0x28]
            ldp     fp, lr, [sp], #0x50
            ret     lr
 
G_M000_IG18:                ;; offset=0x02B8
            ldr     w0, [fp, #0x20]
            str     w0, [x19, #0x18]
            mov     x0, x19
            movz    x1, #0x63B8
            movk    x1, #0xB25 LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
            mov     x0, xzr
            mov     w1, wzr
 
G_M000_IG19:                ;; offset=0x02E0
            ldr     x23, [sp, #0x48]
            ldp     x21, x22, [sp, #0x38]
            ldp     x19, x20, [sp, #0x28]
            ldp     fp, lr, [sp], #0x50
            ret     lr
 
G_M000_IG20:                ;; offset=0x02F4
            movz    x0, #0xC450
            movk    x0, #0xA5B LSL #16
            movk    x0, #1 LSL #32
            ldr     x0, [x0]
            blr     x0
            brk     #0
 
G_M000_IG21:                ;; offset=0x030C
            bl      CORINFO_HELP_RNGCHKFAIL
            brk     #0
 
RWD00  	dq	8040201008040201h, 8040201008040201h

; Total bytes of code 788
