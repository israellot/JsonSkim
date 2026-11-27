; Assembly listing for method PublicFixtureStudy.SkimContext:__SimdJsonRead6(byref):PublicFixtureStudy.PluginVersion (Tier1)
; Emitting BLENDED_CODE for generic ARM64 on Apple
; Tier1 code
; optimized code
; optimized using Synthesized PGO
; fp based frame
; fully interruptible
; with Synthesized PGO: fgCalledCount is 114880
; 94 inlinees with PGO data; 153 single block inlinees; 0 inlinees without PGO data

G_M000_IG01:                ;; offset=0x0000
            stp     d8, d9, [sp, #-0x50]!
            str     d10, [sp, #0x10]
            stp     x19, x20, [sp, #0x18]
            stp     x21, x22, [sp, #0x28]
            stp     x23, x24, [sp, #0x38]
            str     x25, [sp, #0x48]
            sub     sp, sp, #0x410
            stp     fp, lr, [sp]
            mov     fp, sp
            movi    v16.16b, #0
            add     x9, fp, #80
            add     x10, fp, #976
            stp     q16, q16, [x9, #-0x40]
            stp     q16, q16, [x9, #-0x20]
            bfm     x9, xzr, #0, #5
            dczva   x9
            add     x9, x9, #64
            cmp     x9, x10
            blo     pc-16 (-4 instructions)
            stp     q16, q16, [x10]
            stp     q16, q16, [x10, #0x20]
            mov     x19, x0
 
G_M000_IG02:                ;; offset=0x0058
            ldr     w0, [x19, #0x18]
            ldr     w1, [x19, #0x10]
            cmp     w0, w1
            bge     G_M000_IG12
 
G_M000_IG03:                ;; offset=0x0068
            ldr     w0, [x19, #0x1C]
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bhs     G_M000_IG12
            sxtw    w1, w0
            ldr     x2, [x19]
            ldrb    w1, [x2, w1, UXTW #2]
            cmp     w1, #123
            bne     G_M000_IG12
 
G_M000_IG04:                ;; offset=0x008C
            add     w0, w0, #1
            str     w0, [x19, #0x1C]
 
G_M000_IG05:                ;; offset=0x0094
            ldr     w0, [x19, #0x18]
            cmp     w0, #64
            bge     G_M000_IG128
 
G_M000_IG06:                ;; offset=0x00A0
            ldr     w0, [x19, #0x18]
            add     w0, w0, #1
            str     w0, [x19, #0x18]
            add     x0, fp, #0x400
            stp     xzr, xzr, [x0]
            ldr     w0, [x19, #0x1C]
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bhs     G_M000_IG08
 
G_M000_IG07:                ;; offset=0x00C4
            ldr     x2, [x19]
            ldrb    w2, [x2, w0, UXTW #2]
            cmp     w2, #32
            ble     G_M000_IG134
 
G_M000_IG08:                ;; offset=0x00D4
            ldr     w0, [x19, #0x1C]
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bhs     G_M000_IG31
            sxtw    w1, w0
            ldr     x2, [x19]
            ldrb    w1, [x2, w1, UXTW #2]
            cmp     w1, #125
            bne     G_M000_IG31
 
G_M000_IG09:                ;; offset=0x00F8
            add     w0, w0, #1
            str     w0, [x19, #0x1C]
            ldr     w0, [x19, #0x18]
            sub     w0, w0, #1
            str     w0, [x19, #0x18]
 
G_M000_IG10:                ;; offset=0x010C
            ldr     x0, [fp, #0x400]
            ldr     x1, [fp, #0x408]
 
G_M000_IG11:                ;; offset=0x0114
            ldp     fp, lr, [sp]
            add     sp, sp, #0x410
            ldr     x25, [sp, #0x48]
            ldp     x23, x24, [sp, #0x38]
            ldp     x21, x22, [sp, #0x28]
            ldp     x19, x20, [sp, #0x18]
            ldr     d10, [sp, #0x10]
            ldp     d8, d9, [sp], #0x50
            ret     lr
 
G_M000_IG12:                ;; offset=0x0138
            mov     x0, x19
            movz    x1, #0xCD80
            movk    x1, #0x9BE LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
            b       G_M000_IG05
 
G_M000_IG13:                ;; offset=0x0154
            ldr     w0, [x19, #0x08]
            sub     w0, w0, #64
            cmp     w20, w0
            bgt     G_M000_IG49
 
G_M000_IG14:                ;; offset=0x0164
            ldr     x0, [x19]
            sxtw    x1, w20
            ldr     q0, [x0, x1]
            str     q0, [fp, #0xB0]
            add     w1, w20, #16
            sxtw    x1, w1
            ldr     q1, [x0, x1]
            str     q1, [fp, #0xA0]
            add     w1, w20, #32
            sxtw    x1, w1
            ldr     q2, [x0, x1]
            str     q2, [fp, #0x90]
            add     w1, w20, #48
            sxtw    x1, w1
            ldr     q3, [x0, x1]
            str     q3, [fp, #0x80]
            orr     v16.16b, v0.16b, v1.16b
            orr     v17.16b, v2.16b, v3.16b
            orr     v16.16b, v16.16b, v17.16b
            umaxv   b16, v16.16b
            umov    w0, v16.b[0]
            cmp     w0, #128
            bge     G_M000_IG205
 
G_M000_IG15:                ;; offset=0x01C0
            movi    v8.16b, #0x22
            cmeq    v16.16b, v0.16b, v8.16b
            movi    v9.16b, #0x5C
            cmeq    v17.16b, v0.16b, v9.16b
            orr     v16.16b, v16.16b, v17.16b
            movi    v10.16b, #0x20
            cmhi    v17.16b, v10.16b, v0.16b
            orr     v16.16b, v16.16b, v17.16b
            cmeq    v17.16b, v1.16b, v8.16b
            cmeq    v18.16b, v1.16b, v9.16b
            orr     v17.16b, v17.16b, v18.16b
            cmhi    v18.16b, v10.16b, v1.16b
            orr     v17.16b, v17.16b, v18.16b
            cmeq    v18.16b, v2.16b, v8.16b
            cmeq    v19.16b, v2.16b, v9.16b
            orr     v18.16b, v18.16b, v19.16b
            cmhi    v19.16b, v10.16b, v2.16b
            orr     v18.16b, v18.16b, v19.16b
            cmeq    v19.16b, v3.16b, v8.16b
            cmeq    v20.16b, v3.16b, v9.16b
            orr     v19.16b, v19.16b, v20.16b
            cmhi    v20.16b, v10.16b, v3.16b
            orr     v19.16b, v19.16b, v20.16b
            ldr     q20, [@RWD00]
            and     v16.16b, v16.16b, v20.16b
            and     v17.16b, v17.16b, v20.16b
            addp    v16.16b, v16.16b, v17.16b
            and     v17.16b, v18.16b, v20.16b
            and     v18.16b, v19.16b, v20.16b
            addp    v17.16b, v17.16b, v18.16b
            addp    v16.16b, v16.16b, v17.16b
            addp    v16.16b, v16.16b, v16.16b
            umov    x0, v16.d[0]
            str     x0, [x19, #0x28]
            add     w0, w20, #64
            str     w0, [x19, #0x20]
            mov     w21, wzr
            b       G_M000_IG49
 
G_M000_IG16:                ;; offset=0x0258
            str     wzr, [fp, #0x78]
            str     wzr, [fp, #0x70]
            ldr     w0, [x19, #0x1C]
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bhs     G_M000_IG77
            ldr     w0, [x19, #0x1C]
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bhs     G_M000_IG248
            ldr     x1, [x19]
            ldrb    w0, [x1, w0, UXTW #2]
            cmp     w0, #34
            bne     G_M000_IG77
 
G_M000_IG17:                ;; offset=0x0290
            ldr     w0, [x19, #0x1C]
            add     w0, w0, #1
            str     w0, [x19, #0x1C]
 
G_M000_IG18:                ;; offset=0x029C
            ldr     w20, [x19, #0x1C]
            str     w20, [fp, #0x78]
 
G_M000_IG19:                ;; offset=0x02A4
            ldr     w0, [fp, #0x78]
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bge     G_M000_IG215
            ldr     w21, [fp, #0x78]
            ldr     w0, [x19, #0x20]
            sub     w0, w21, w0
            add     w22, w0, #64
            cmp     w22, #64
            bhs     G_M000_IG78
 
G_M000_IG20:                ;; offset=0x02CC
            ldr     x0, [x19, #0x28]
            lsr     x0, x0, x22
            cmp     w22, #64
            bhs     G_M000_IG23
 
G_M000_IG21:                ;; offset=0x02DC
            cbz     x0, G_M000_IG81
 
G_M000_IG22:                ;; offset=0x02E0
            ldr     w1, [fp, #0x78]
            rbit    x0, x0
            clz     x0, x0
            add     w0, w1, w0
            str     w0, [fp, #0x78]
 
G_M000_IG23:                ;; offset=0x02F4
            ldr     w0, [fp, #0x78]
            mov     w1, w0
            add     w1, w1, #1
            str     w1, [fp, #0x78]
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bhs     G_M000_IG248
            ldr     x1, [x19]
            ldrb    w21, [x1, w0, UXTW #2]
            cmp     w21, #34
            bne     G_M000_IG82
 
G_M000_IG24:                ;; offset=0x0320
            ldr     w0, [fp, #0x78]
            str     w0, [x19, #0x1C]
            ldr     w0, [fp, #0x78]
            sub     w0, w0, w20
            sub     w0, w0, #1
            mov     w0, w0
            add     x0, x0, w20, UXTW
            ldr     w1, [x19, #0x08]
            cmp     x0, x1
            bhi     G_M000_IG245
 
G_M000_IG25:                ;; offset=0x0348
            ldr     w0, [x19, #0x1C]
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bhs     G_M000_IG27
 
G_M000_IG26:                ;; offset=0x0358
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bhs     G_M000_IG248
            ldr     x1, [x19]
            ldrb    w1, [x1, w0, UXTW #2]
            cmp     w1, #32
            ble     G_M000_IG225
 
G_M000_IG27:                ;; offset=0x0374
            ldr     w0, [x19, #0x1C]
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bhs     G_M000_IG229
 
G_M000_IG28:                ;; offset=0x0384
            ldr     w0, [x19, #0x1C]
            add     w1, w0, #1
            str     w1, [x19, #0x1C]
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bhs     G_M000_IG248
            ldr     x1, [x19]
            ldrb    w20, [x1, w0, UXTW #2]
            cmp     w20, #44
            bne     G_M000_IG126
 
G_M000_IG29:                ;; offset=0x03AC
            stp     xzr, xzr, [fp, #0x10]
            ldr     w0, [x19, #0x1C]
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bhs     G_M000_IG31
 
G_M000_IG30:                ;; offset=0x03C0
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bhs     G_M000_IG248
            ldr     x1, [x19]
            ldrb    w1, [x1, w0, UXTW #2]
            cmp     w1, #32
            ble     G_M000_IG235
 
G_M000_IG31:                ;; offset=0x03DC
            ldr     x20, [x19]
            ldr     w0, [x19, #0x1C]
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bhs     G_M000_IG59
            ldrb    w1, [x20, w0, SXTW #2]
            cmp     w1, #34
            bne     G_M000_IG59
            add     w21, w0, #1
            ldr     w0, [x19, #0x20]
            sub     w0, w21, w0
            add     w22, w0, #64
            cmp     w22, #64
            bhs     G_M000_IG56
 
G_M000_IG32:                ;; offset=0x0414
            ldr     x0, [x19, #0x28]
            lsr     x0, x0, x22
            cmp     w22, #64
            bhs     G_M000_IG59
 
G_M000_IG33:                ;; offset=0x0424
            cbz     x0, G_M000_IG59
 
G_M000_IG34:                ;; offset=0x0428
            rbit    x0, x0
            clz     x0, x0
            add     w0, w21, w0
            ldr     x1, [x19]
            ldrb    w1, [x1, w0, SXTW #2]
            cmp     w1, #34
            bne     G_M000_IG59
 
G_M000_IG35:                ;; offset=0x0444
            ldr     w1, [x19, #0x08]
            sub     w2, w1, #2
            cmp     w0, w2
            bge     G_M000_IG59
            add     w2, w0, #1
            ldrb    w2, [x20, w2, SXTW #2]
            cmp     w2, #58
            bne     G_M000_IG59
            add     w2, w0, #2
            ldrb    w3, [x20, w2, SXTW #2]
            cmp     w3, #32
            beq     G_M000_IG141
 
G_M000_IG36:                ;; offset=0x0474
            cmp     w2, w1
            bhs     G_M000_IG59
            ldrb    w1, [x20, w2, SXTW #2]
            cmp     w1, #32
            ble     G_M000_IG59
            sub     w22, w0, w21
            sxtw    x0, w21
            add     x20, x20, x0
            str     w2, [x19, #0x1C]
            mov     w21, wzr
 
G_M000_IG37:                ;; offset=0x049C
            cbnz    w21, G_M000_IG169
            cmp     w22, #7
            beq     G_M000_IG53
 
G_M000_IG38:                ;; offset=0x04A8
            mov     w23, wzr
 
G_M000_IG39:                ;; offset=0x04AC
            cbnz    w23, G_M000_IG103
 
G_M000_IG40:                ;; offset=0x04B0
            cbnz    w21, G_M000_IG186
            cmp     w22, #12
            beq     G_M000_IG54
 
G_M000_IG41:                ;; offset=0x04BC
            mov     w21, wzr
 
G_M000_IG42:                ;; offset=0x04C0
            cbnz    w21, G_M000_IG91
 
G_M000_IG43:                ;; offset=0x04C4
            ldr     w0, [x19, #0x1C]
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bhs     G_M000_IG45
 
G_M000_IG44:                ;; offset=0x04D4
            cmp     w0, w1
            bhs     G_M000_IG248
            ldr     x2, [x19]
            ldrb    w2, [x2, w0, UXTW #2]
            cmp     w2, #32
            ble     G_M000_IG198
 
G_M000_IG45:                ;; offset=0x04EC
            ldr     w0, [x19, #0x1C]
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bhs     G_M000_IG202
 
G_M000_IG46:                ;; offset=0x04FC
            ldr     w0, [x19, #0x1C]
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bhs     G_M000_IG248
            ldr     x1, [x19]
            ldrb    w20, [x1, w0, UXTW #2]
            mov     w0, #123
            cmp     w20, #91
            ccmp    w20, w0, z, ne
            beq     G_M000_IG203
 
G_M000_IG47:                ;; offset=0x0524
            cmp     w20, #48
            bge     G_M000_IG84
 
G_M000_IG48:                ;; offset=0x052C
            cmp     w20, #34
            bne     G_M000_IG204
            ldr     w0, [x19, #0x1C]
            add     w20, w0, #1
            ldr     w0, [x19, #0x20]
            sub     w0, w20, w0
            add     w21, w0, #64
            cmp     w21, #64
            bhs     G_M000_IG13
 
G_M000_IG49:                ;; offset=0x0550
            ldr     x0, [x19, #0x28]
            lsr     x0, x0, x21
            cmp     w21, #64
            bhs     G_M000_IG16
 
G_M000_IG50:                ;; offset=0x0560
            cbz     x0, G_M000_IG16
 
G_M000_IG51:                ;; offset=0x0564
            rbit    x0, x0
            clz     x0, x0
            add     w0, w20, w0
            ldr     x1, [x19]
            ldrb    w1, [x1, w0, SXTW #2]
            cmp     w1, #34
            bne     G_M000_IG16
 
G_M000_IG52:                ;; offset=0x0580
            add     w0, w0, #1
            str     w0, [x19, #0x1C]
            b       G_M000_IG25
 
G_M000_IG53:                ;; offset=0x058C
            ldr     w0, [x20]
            movz    w1, #0x6576
            movk    w1, #0x7372 LSL #16
            sub     w0, w0, w1
            ldr     w1, [x20, #0x03]
            movz    w2, #0x6973
            movk    w2, #0x6E6F LSL #16
            sub     w1, w1, w2
            orr     w0, w0, w1
            cmp     w0, #0
            cset    x23, eq
            b       G_M000_IG39
 
G_M000_IG54:                ;; offset=0x05BC
            movz    x2, #0x1008
            movk    x2, #65 LSL #16
            movk    x2, #1 LSL #32
            cmp     x20, x2
            beq     G_M000_IG185
            ldr     x0, [x20]
            movz    x1, #0x6572
            movk    x1, #0x7571 LSL #16
            movk    x1, #0x7269 LSL #32
            movk    x1, #0x6465 LSL #48
            sub     x0, x0, x1
            ldr     x1, [x20, #0x04]
            movz    x2, #0x7269
            movk    x2, #0x6465 LSL #16
            movk    x2, #0x6F43 LSL #32
            movk    x2, #0x6572 LSL #48
            sub     x1, x1, x2
            orr     x0, x0, x1
            cmp     x0, #0
            cset    x21, eq
 
G_M000_IG55:                ;; offset=0x060C
            b       G_M000_IG42
 
G_M000_IG56:                ;; offset=0x0610
            ldr     w0, [x19, #0x08]
            sub     w0, w0, #64
            cmp     w21, w0
            bgt     G_M000_IG32
 
G_M000_IG57:                ;; offset=0x0620
            ldr     x0, [x19]
            sxtw    x1, w21
            ldr     q0, [x0, x1]
            str     q0, [fp, #0x3E0]
            add     w1, w21, #16
            sxtw    x1, w1
            ldr     q1, [x0, x1]
            str     q1, [fp, #0x3D0]
            add     w1, w21, #32
            sxtw    x1, w1
            ldr     q2, [x0, x1]
            str     q2, [fp, #0x3C0]
            add     w1, w21, #48
            sxtw    x1, w1
            ldr     q3, [x0, x1]
            str     q3, [fp, #0x3B0]
            orr     v16.16b, v0.16b, v1.16b
            orr     v17.16b, v2.16b, v3.16b
            orr     v16.16b, v16.16b, v17.16b
            umaxv   b16, v16.16b
            umov    w0, v16.b[0]
            cmp     w0, #128
            bge     G_M000_IG138
 
G_M000_IG58:                ;; offset=0x067C
            movi    v8.16b, #0x22
            cmeq    v16.16b, v0.16b, v8.16b
            movi    v9.16b, #0x5C
            cmeq    v17.16b, v0.16b, v9.16b
            orr     v16.16b, v16.16b, v17.16b
            movi    v10.16b, #0x20
            cmhi    v17.16b, v10.16b, v0.16b
            orr     v16.16b, v16.16b, v17.16b
            cmeq    v17.16b, v1.16b, v8.16b
            cmeq    v18.16b, v1.16b, v9.16b
            orr     v17.16b, v17.16b, v18.16b
            cmhi    v18.16b, v10.16b, v1.16b
            orr     v17.16b, v17.16b, v18.16b
            cmeq    v18.16b, v2.16b, v8.16b
            cmeq    v19.16b, v2.16b, v9.16b
            orr     v18.16b, v18.16b, v19.16b
            cmhi    v19.16b, v10.16b, v2.16b
            orr     v18.16b, v18.16b, v19.16b
            cmeq    v19.16b, v3.16b, v8.16b
            cmeq    v20.16b, v3.16b, v9.16b
            orr     v19.16b, v19.16b, v20.16b
            cmhi    v20.16b, v10.16b, v3.16b
            orr     v19.16b, v19.16b, v20.16b
            ldr     q20, [@RWD00]
            and     v16.16b, v16.16b, v20.16b
            and     v17.16b, v17.16b, v20.16b
            addp    v16.16b, v16.16b, v17.16b
            and     v17.16b, v18.16b, v20.16b
            and     v18.16b, v19.16b, v20.16b
            addp    v17.16b, v17.16b, v18.16b
            addp    v16.16b, v16.16b, v17.16b
            addp    v16.16b, v16.16b, v16.16b
            umov    x0, v16.d[0]
            str     x0, [x19, #0x28]
            add     w0, w21, #64
            str     w0, [x19, #0x20]
            mov     w22, wzr
            b       G_M000_IG32
 
G_M000_IG59:                ;; offset=0x0714
            str     wzr, [fp, #0x3A8]
            str     wzr, [fp, #0x3A0]
            mov     w21, wzr
            ldr     w0, [x19, #0x1C]
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bhs     G_M000_IG70
            sxtw    w1, w0
            ldr     x2, [x19]
            ldrb    w1, [x2, w1, UXTW #2]
            cmp     w1, #34
            bne     G_M000_IG70
 
G_M000_IG60:                ;; offset=0x0744
            add     w0, w0, #1
            str     w0, [x19, #0x1C]
 
G_M000_IG61:                ;; offset=0x074C
            ldr     w20, [x19, #0x1C]
            str     w20, [fp, #0x3A8]
 
G_M000_IG62:                ;; offset=0x0754
            ldr     w0, [fp, #0x3A8]
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bge     G_M000_IG149
            ldr     w22, [fp, #0x3A8]
            ldr     w0, [x19, #0x20]
            sub     w0, w22, w0
            add     w23, w0, #64
            cmp     w23, #64
            bhs     G_M000_IG71
 
G_M000_IG63:                ;; offset=0x077C
            ldr     x0, [x19, #0x28]
            lsr     x0, x0, x23
            cmp     w23, #64
            bhs     G_M000_IG66
 
G_M000_IG64:                ;; offset=0x078C
            cbz     x0, G_M000_IG74
 
G_M000_IG65:                ;; offset=0x0790
            ldr     w1, [fp, #0x3A8]
            rbit    x0, x0
            clz     x0, x0
            add     w0, w1, w0
            str     w0, [fp, #0x3A8]
 
G_M000_IG66:                ;; offset=0x07A4
            ldr     w0, [fp, #0x3A8]
            mov     w1, w0
            add     w1, w1, #1
            str     w1, [fp, #0x3A8]
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bhs     G_M000_IG248
            ldr     x1, [x19]
            ldrb    w22, [x1, w0, UXTW #2]
            cmp     w22, #34
            bne     G_M000_IG75
 
G_M000_IG67:                ;; offset=0x07D0
            ldr     w0, [fp, #0x3A8]
            str     w0, [x19, #0x1C]
            ldr     w0, [fp, #0x3A8]
            sub     w0, w0, w20
            sub     w22, w0, #1
            mov     w0, w20
            add     x1, x0, w22, UXTW
            ldr     w2, [x19, #0x08]
            cmp     x1, x2
            bhi     G_M000_IG245
            ldr     x1, [x19]
            add     x20, x1, x0
 
G_M000_IG68:                ;; offset=0x0800
            ldr     w0, [x19, #0x1C]
            ldr     w1, [x19, #0x08]
            sub     w2, w1, #2
            cmp     w0, w2
            bge     G_M000_IG151
            cmp     w0, w1
            bhs     G_M000_IG248
            ldr     x2, [x19]
            ldrb    w2, [x2, w0, UXTW #2]
            cmp     w2, #58
            bne     G_M000_IG151
            add     w2, w0, #1
            ldr     x3, [x19]
            ldrb    w3, [x3, w2, UXTW #2]
            cmp     w3, #32
            beq     G_M000_IG150
 
G_M000_IG69:                ;; offset=0x0840
            cmp     w3, #32
            ble     G_M000_IG151
            str     w2, [x19, #0x1C]
            b       G_M000_IG37
 
G_M000_IG70:                ;; offset=0x0850
            mov     x0, x19
            movz    x1, #0xCD80
            movk    x1, #0x9BE LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
            b       G_M000_IG61
 
G_M000_IG71:                ;; offset=0x086C
            ldr     w0, [x19, #0x08]
            sub     w0, w0, #64
            cmp     w22, w0
            bgt     G_M000_IG63
 
G_M000_IG72:                ;; offset=0x087C
            ldr     x0, [x19]
            sxtw    x1, w22
            ldr     q0, [x0, x1]
            str     q0, [fp, #0x390]
            add     w1, w22, #16
            sxtw    x1, w1
            ldr     q1, [x0, x1]
            str     q1, [fp, #0x380]
            add     w1, w22, #32
            sxtw    x1, w1
            ldr     q2, [x0, x1]
            str     q2, [fp, #0x370]
            add     w1, w22, #48
            sxtw    x1, w1
            ldr     q3, [x0, x1]
            str     q3, [fp, #0x360]
            orr     v16.16b, v0.16b, v1.16b
            orr     v17.16b, v2.16b, v3.16b
            orr     v16.16b, v16.16b, v17.16b
            umaxv   b16, v16.16b
            umov    w0, v16.b[0]
            cmp     w0, #128
            bge     G_M000_IG143
 
G_M000_IG73:                ;; offset=0x08D8
            movi    v8.16b, #0x22
            cmeq    v16.16b, v0.16b, v8.16b
            movi    v9.16b, #0x5C
            cmeq    v17.16b, v0.16b, v9.16b
            orr     v16.16b, v16.16b, v17.16b
            movi    v10.16b, #0x20
            cmhi    v17.16b, v10.16b, v0.16b
            orr     v16.16b, v16.16b, v17.16b
            cmeq    v17.16b, v1.16b, v8.16b
            cmeq    v18.16b, v1.16b, v9.16b
            orr     v17.16b, v17.16b, v18.16b
            cmhi    v18.16b, v10.16b, v1.16b
            orr     v17.16b, v17.16b, v18.16b
            cmeq    v18.16b, v2.16b, v8.16b
            cmeq    v19.16b, v2.16b, v9.16b
            orr     v18.16b, v18.16b, v19.16b
            cmhi    v19.16b, v10.16b, v2.16b
            orr     v18.16b, v18.16b, v19.16b
            cmeq    v19.16b, v3.16b, v8.16b
            cmeq    v20.16b, v3.16b, v9.16b
            orr     v19.16b, v19.16b, v20.16b
            cmhi    v20.16b, v10.16b, v3.16b
            orr     v19.16b, v19.16b, v20.16b
            ldr     q20, [@RWD00]
            and     v16.16b, v16.16b, v20.16b
            and     v17.16b, v17.16b, v20.16b
            addp    v16.16b, v16.16b, v17.16b
            and     v17.16b, v18.16b, v20.16b
            and     v18.16b, v19.16b, v20.16b
            addp    v17.16b, v17.16b, v18.16b
            addp    v16.16b, v16.16b, v17.16b
            addp    v16.16b, v16.16b, v16.16b
            umov    x0, v16.d[0]
            str     x0, [x19, #0x28]
            add     w0, w22, #64
            str     w0, [x19, #0x20]
            mov     w23, wzr
            b       G_M000_IG63
 
G_M000_IG74:                ;; offset=0x0970
            ldr     w0, [x19, #0x20]
            str     w0, [fp, #0x3A8]
            b       G_M000_IG62
 
G_M000_IG75:                ;; offset=0x097C
            cmp     w22, #92
            bne     G_M000_IG147
 
G_M000_IG76:                ;; offset=0x0984
            mov     w21, #1
            ldp     x0, x1, [x19]
            add     x2, fp, #936
            add     x3, fp, #928
            movz    x4, #0xD1B8
            movk    x4, #0x9BE LSL #16
            movk    x4, #1 LSL #32
            ldr     x4, [x4]
            blr     x4
            cbz     w0, G_M000_IG148
            b       G_M000_IG62
 
G_M000_IG77:                ;; offset=0x09B0
            mov     x0, x19
            movz    x1, #0xCD80
            movk    x1, #0x9BE LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
            b       G_M000_IG18
 
G_M000_IG78:                ;; offset=0x09CC
            ldr     w0, [x19, #0x08]
            sub     w0, w0, #64
            cmp     w21, w0
            bgt     G_M000_IG20
 
G_M000_IG79:                ;; offset=0x09DC
            ldr     x0, [x19]
            sxtw    x1, w21
            ldr     q0, [x0, x1]
            str     q0, [fp, #0x60]
            add     w1, w21, #16
            sxtw    x1, w1
            ldr     q1, [x0, x1]
            str     q1, [fp, #0x50]
            add     w1, w21, #32
            sxtw    x1, w1
            ldr     q2, [x0, x1]
            str     q2, [fp, #0x40]
            add     w1, w21, #48
            sxtw    x1, w1
            ldr     q3, [x0, x1]
            str     q3, [fp, #0x30]
            orr     v16.16b, v0.16b, v1.16b
            orr     v17.16b, v2.16b, v3.16b
            orr     v16.16b, v16.16b, v17.16b
            umaxv   b16, v16.16b
            umov    w0, v16.b[0]
            cmp     w0, #128
            bge     G_M000_IG209
 
G_M000_IG80:                ;; offset=0x0A38
            movi    v8.16b, #0x22
            cmeq    v16.16b, v0.16b, v8.16b
            movi    v9.16b, #0x5C
            cmeq    v17.16b, v0.16b, v9.16b
            orr     v16.16b, v16.16b, v17.16b
            movi    v10.16b, #0x20
            cmhi    v17.16b, v10.16b, v0.16b
            orr     v16.16b, v16.16b, v17.16b
            cmeq    v17.16b, v1.16b, v8.16b
            cmeq    v18.16b, v1.16b, v9.16b
            orr     v17.16b, v17.16b, v18.16b
            cmhi    v18.16b, v10.16b, v1.16b
            orr     v17.16b, v17.16b, v18.16b
            cmeq    v18.16b, v2.16b, v8.16b
            cmeq    v19.16b, v2.16b, v9.16b
            orr     v18.16b, v18.16b, v19.16b
            cmhi    v19.16b, v10.16b, v2.16b
            orr     v18.16b, v18.16b, v19.16b
            cmeq    v19.16b, v3.16b, v8.16b
            cmeq    v20.16b, v3.16b, v9.16b
            orr     v19.16b, v19.16b, v20.16b
            cmhi    v20.16b, v10.16b, v3.16b
            orr     v19.16b, v19.16b, v20.16b
            ldr     q20, [@RWD00]
            and     v16.16b, v16.16b, v20.16b
            and     v17.16b, v17.16b, v20.16b
            addp    v16.16b, v16.16b, v17.16b
            and     v17.16b, v18.16b, v20.16b
            and     v18.16b, v19.16b, v20.16b
            addp    v17.16b, v17.16b, v18.16b
            addp    v16.16b, v16.16b, v17.16b
            addp    v16.16b, v16.16b, v16.16b
            umov    x0, v16.d[0]
            str     x0, [x19, #0x28]
            add     w0, w21, #64
            str     w0, [x19, #0x20]
            mov     w22, wzr
            b       G_M000_IG20
 
G_M000_IG81:                ;; offset=0x0AD0
            ldr     w0, [x19, #0x20]
            str     w0, [fp, #0x78]
            b       G_M000_IG19
 
G_M000_IG82:                ;; offset=0x0ADC
            cmp     w21, #92
            bne     G_M000_IG213
 
G_M000_IG83:                ;; offset=0x0AE4
            ldp     x0, x1, [x19]
            add     x2, fp, #120
            add     x3, fp, #112
            movz    x4, #0xD1B8
            movk    x4, #0x9BE LSL #16
            movk    x4, #1 LSL #32
            ldr     x4, [x4]
            blr     x4
            cbz     w0, G_M000_IG214
            b       G_M000_IG19
 
G_M000_IG84:                ;; offset=0x0B0C
            cmp     w20, #57
            ble     G_M000_IG219
            cmp     w20, #102
            bne     G_M000_IG87
 
G_M000_IG85:                ;; offset=0x0B1C
            ldp     x0, x1, [x19]
            stp     x0, x1, [fp, #0xC8]
 
G_M000_IG86:                ;; offset=0x0B24
            ldr     w0, [x19, #0x1C]
            ldr     w1, [fp, #0xD0]
            sub     w1, w1, w0
            mov     w2, w0
            add     x2, x2, w1, UXTW
            ldr     w3, [fp, #0xD0]
            cmp     x2, x3
            bhi     G_M000_IG245
            ldr     x2, [fp, #0xC8]
            mov     w0, w0
            add     x0, x2, x0
            cmp     w1, #5
            blt     G_M000_IG218
            movz    x1, #0xCD70
            movk    x1, #0x576 LSL #16
            movk    x1, #1 LSL #32
            ldr     w2, [x0]
            ldr     w0, [x0, #0x01]
            ldr     w3, [x1]
            ldr     w1, [x1, #0x01]
            cmp     w2, w3
            ccmp    w0, w1, 0, eq
            cset    x0, eq
            cbz     w0, G_M000_IG218
            ldr     w0, [x19, #0x1C]
            add     w0, w0, #5
            str     w0, [x19, #0x1C]
            b       G_M000_IG25
 
G_M000_IG87:                ;; offset=0x0B94
            cmp     w20, #110
            beq     G_M000_IG216
            cmp     w20, #116
            bne     G_M000_IG218
 
G_M000_IG88:                ;; offset=0x0BA4
            ldp     x0, x1, [x19]
            stp     x0, x1, [fp, #0xC8]
 
G_M000_IG89:                ;; offset=0x0BAC
            ldr     w0, [x19, #0x1C]
            ldr     w1, [fp, #0xD0]
            sub     w1, w1, w0
            mov     w2, w0
            add     x2, x2, w1, UXTW
            ldr     w3, [fp, #0xD0]
            cmp     x2, x3
            bhi     G_M000_IG245
            ldr     x2, [fp, #0xC8]
            mov     w0, w0
            add     x0, x2, x0
            cmp     w1, #4
            blt     G_M000_IG218
            movz    x1, #0xCD78
            movk    x1, #0x576 LSL #16
            movk    x1, #1 LSL #32
            ldr     w0, [x0]
            ldr     w1, [x1]
            cmp     w0, w1
            cset    x0, eq
            cbz     w0, G_M000_IG218
 
G_M000_IG90:                ;; offset=0x0C00
            ldr     w0, [x19, #0x1C]
            add     w0, w0, #4
            str     w0, [x19, #0x1C]
            b       G_M000_IG25
 
G_M000_IG91:                ;; offset=0x0C10
            ldp     x0, x1, [x19]
            stp     x0, x1, [fp, #0x1E0]
 
G_M000_IG92:                ;; offset=0x0C18
            ldr     w1, [x19, #0x1C]
            ldr     w0, [fp, #0x1E8]
            sub     w0, w0, w1
            mov     w1, w1
            add     x2, x1, w0, UXTW
            ldr     w3, [fp, #0x1E8]
            cmp     x2, x3
            bhi     G_M000_IG245
            ldr     x2, [fp, #0x1E0]
            add     x1, x2, x1
            cmp     w0, #4
            blt     G_M000_IG93
            ldr     w1, [x1]
            movz    w0, #0x756E
            movk    w0, #0x6C6C LSL #16
            sub     w1, w1, w0
            cmp     w1, #0
            cset    x1, eq
            cbnz    w1, G_M000_IG187
 
G_M000_IG93:                ;; offset=0x0C64
            mov     w1, wzr
 
G_M000_IG94:                ;; offset=0x0C68
            cbnz    w1, G_M000_IG192
            strb    wzr, [fp, #0x1D8]
            movi    v16.16b, #0
            str     xzr, [fp, #0x118]
            stp     q16, q16, [fp, #0x120]
            stp     q16, q16, [fp, #0x140]
            stp     q16, q16, [fp, #0x160]
            stp     q16, q16, [fp, #0x180]
            stp     q16, q16, [fp, #0x1A0]
            str     q16, [fp, #0x1C0]
            str     xzr, [fp, #0x1D0]
            ldr     w20, [x19, #0x1C]
            add     x1, fp, #472
            mov     x0, x19
            movz    x2, #0xCDB0
            movk    x2, #0x9BE LSL #16
            movk    x2, #1 LSL #32
            ldr     x2, [x2]
            blr     x2
            mov     w21, w1
            ldrb    w2, [fp, #0x1D8]
            cbnz    w2, G_M000_IG191
            movz    x2, #0x82B8
            movk    x2, #0x4CE0 LSL #16
            movk    x2, #1 LSL #32
            ldr     x20, [x2]
            cbz     w21, G_M000_IG188
 
G_M000_IG95:                ;; offset=0x0CD4
            mov     x22, x0
 
G_M000_IG96:                ;; offset=0x0CD8
            str     x22, [fp, #0x110]
            cbz     x22, G_M000_IG241
            add     x2, fp, #256
            add     x3, fp, #248
            mov     x0, x22
            mov     w1, w21
            movz    x4, #0x47E0
            movk    x4, #0x99C LSL #16
            movk    x4, #1 LSL #32
            ldr     x4, [x4]
            blr     x4
            sub     w3, w0, w22
            ldr     w0, [fp, #0x100]
            add     w23, w3, w0
            cmp     w3, w21
            bne     G_M000_IG189
 
G_M000_IG97:                ;; offset=0x0D18
            cbz     w23, G_M000_IG100
 
G_M000_IG98:                ;; offset=0x0D1C
            sxtw    x1, w23
            movz    x0, #0x89F0
            movk    x0, #0x916 LSL #16
            movk    x0, #1 LSL #32
            bl      System.String:FastAllocateString(ptr,nint):System.String
            mov     x24, x0
            ldrsb   wzr, [x24]
            add     x4, x24, #12
            str     x4, [fp, #0x108]
            ldr     x25, [fp, #0x108]
            cbz     x25, G_M000_IG243
            orr     w4, w21, w23
            tbnz    w4, #31, G_M000_IG244
            add     x4, fp, #240
            add     x5, fp, #232
            mov     x0, x22
            mov     w1, w21
            mov     x2, x25
            mov     w3, w23
            movz    x6, #0x4DC8
            movk    x6, #0x951 LSL #16
            movk    x6, #1 LSL #32
            ldr     x6, [x6]
            blr     x6
            ldr     w0, [fp, #0xF0]
            sub     w5, w0, w22
            ldr     x0, [fp, #0xE8]
            sub     x0, x0, x25
            add     x0, x0, x0,  LSR #63
            asr     x6, x0, #1
            cmp     w5, w21
            bne     G_M000_IG190
 
G_M000_IG99:                ;; offset=0x0D9C
            str     xzr, [fp, #0x108]
            b       G_M000_IG101
 
G_M000_IG100:                ;; offset=0x0DA4
            movz    x24, #0xC008
            movk    x24, #0x6DE LSL #16
            movk    x24, #1 LSL #32
 
G_M000_IG101:                ;; offset=0x0DB0
            stp     xzr, xzr, [fp, #0x108]
 
G_M000_IG102:                ;; offset=0x0DB4
            str     x24, [fp, #0x408]
            b       G_M000_IG25
 
G_M000_IG103:                ;; offset=0x0DBC
            add     x0, fp, #816
            ldp     x1, xip1, [x19]
            stp     x1, xip1, [x0]
 
G_M000_IG104:                ;; offset=0x0DC8
            ldr     w0, [x19, #0x1C]
            ldr     w1, [fp, #0x338]
            sub     w1, w1, w0
            mov     w0, w0
            add     x2, x0, w1, UXTW
            ldr     w3, [fp, #0x338]
            cmp     x2, x3
            bhi     G_M000_IG245
            ldr     x2, [fp, #0x330]
            add     x0, x2, x0
            cmp     w1, #4
            blt     G_M000_IG105
            ldr     w0, [x0]
            movz    w1, #0x756E
            movk    w1, #0x6C6C LSL #16
            sub     w0, w0, w1
            cmp     w0, #0
            cset    x0, eq
            cbnz    w0, G_M000_IG170
 
G_M000_IG105:                ;; offset=0x0E14
            add     x0, fp, #624
            movi    v16.16b, #0
            stp     q16, q16, [x0]
            stp     q16, q16, [x0, #0x20]
            stp     q16, q16, [x0, #0x40]
            stp     q16, q16, [x0, #0x60]
            stp     q16, q16, [x0, #0x80]
            stp     q16, q16, [x0, #0xA0]
            ldr     w20, [x19, #0x1C]
            str     wzr, [fp, #0x268]
            str     wzr, [fp, #0x260]
            mov     w21, wzr
            ldr     w0, [x19, #0x1C]
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bhs     G_M000_IG171
            sxtw    w2, w0
            cmp     w2, w1
            bhs     G_M000_IG248
            ldr     x1, [x19]
            ldrb    w1, [x1, w2, UXTW #2]
            cmp     w1, #34
            bne     G_M000_IG171
 
G_M000_IG106:                ;; offset=0x0E70
            add     w0, w0, #1
            str     w0, [x19, #0x1C]
 
G_M000_IG107:                ;; offset=0x0E78
            ldr     w22, [x19, #0x1C]
            str     w22, [fp, #0x268]
 
G_M000_IG108:                ;; offset=0x0E80
            ldr     w0, [fp, #0x268]
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bge     G_M000_IG180
            ldr     w23, [fp, #0x268]
            ldr     w0, [x19, #0x20]
            sub     w0, w23, w0
            add     w24, w0, #64
            cmp     w24, #64
            bhs     G_M000_IG118
 
G_M000_IG109:                ;; offset=0x0EA8
            ldr     x0, [x19, #0x28]
            lsr     x0, x0, x24
            cmp     w24, #64
            bhs     G_M000_IG112
 
G_M000_IG110:                ;; offset=0x0EB8
            cbz     x0, G_M000_IG121
 
G_M000_IG111:                ;; offset=0x0EBC
            ldr     w1, [fp, #0x268]
            rbit    x0, x0
            clz     x0, x0
            add     w0, w1, w0
            str     w0, [fp, #0x268]
 
G_M000_IG112:                ;; offset=0x0ED0
            ldr     w0, [fp, #0x268]
            mov     w1, w0
            add     w1, w1, #1
            str     w1, [fp, #0x268]
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bhs     G_M000_IG248
            ldr     x1, [x19]
            ldrb    w23, [x1, w0, UXTW #2]
            cmp     w23, #34
            bne     G_M000_IG176
 
G_M000_IG113:                ;; offset=0x0EFC
            ldr     w0, [fp, #0x268]
            str     w0, [x19, #0x1C]
            ldr     w0, [fp, #0x268]
            sub     w0, w0, w22
            sub     w23, w0, #1
            mov     w0, w22
            add     x1, x0, w23, UXTW
            ldr     w2, [x19, #0x08]
            cmp     x1, x2
            bhi     G_M000_IG245
            ldr     x1, [x19]
            add     x22, x1, x0
 
G_M000_IG114:                ;; offset=0x0F2C
            cbnz    w21, G_M000_IG184
            movz    x2, #0x82B8
            movk    x2, #0x4CE0 LSL #16
            movk    x2, #1 LSL #32
            ldr     x20, [x2]
            cbz     w23, G_M000_IG181
 
G_M000_IG115:                ;; offset=0x0F44
            str     x22, [fp, #0x218]
            cbz     x22, G_M000_IG241
            add     x2, fp, #520
            add     x3, fp, #512
            mov     x0, x22
            mov     w1, w23
            movz    x4, #0x47E0
            movk    x4, #0x99C LSL #16
            movk    x4, #1 LSL #32
            ldr     x4, [x4]
            blr     x4
            sub     w3, w0, w22
            ldr     w0, [fp, #0x208]
            add     w21, w3, w0
            cmp     w3, w23
            bne     G_M000_IG182
 
G_M000_IG116:                ;; offset=0x0F84
            cbnz    w21, G_M000_IG122
 
G_M000_IG117:                ;; offset=0x0F88
            movz    x24, #0xC008
            movk    x24, #0x6DE LSL #16
            movk    x24, #1 LSL #32
            b       G_M000_IG124
 
G_M000_IG118:                ;; offset=0x0F98
            ldr     w0, [x19, #0x08]
            sub     w0, w0, #64
            cmp     w23, w0
            bgt     G_M000_IG109
 
G_M000_IG119:                ;; offset=0x0FA8
            ldr     x0, [x19]
            sxtw    x1, w23
            ldr     q0, [x0, x1]
            str     q0, [fp, #0x250]
            add     w1, w23, #16
            sxtw    x1, w1
            ldr     q1, [x0, x1]
            str     q1, [fp, #0x240]
            add     w1, w23, #32
            sxtw    x1, w1
            ldr     q2, [x0, x1]
            str     q2, [fp, #0x230]
            add     w1, w23, #48
            sxtw    x1, w1
            ldr     q3, [x0, x1]
            str     q3, [fp, #0x220]
            orr     v16.16b, v0.16b, v1.16b
            orr     v17.16b, v2.16b, v3.16b
            orr     v16.16b, v16.16b, v17.16b
            umaxv   b16, v16.16b
            umov    w0, v16.b[0]
            cmp     w0, #128
            bge     G_M000_IG172
 
G_M000_IG120:                ;; offset=0x1004
            movi    v8.16b, #0x22
            cmeq    v16.16b, v0.16b, v8.16b
            movi    v9.16b, #0x5C
            cmeq    v17.16b, v0.16b, v9.16b
            orr     v16.16b, v16.16b, v17.16b
            movi    v10.16b, #0x20
            cmhi    v17.16b, v10.16b, v0.16b
            orr     v16.16b, v16.16b, v17.16b
            cmeq    v17.16b, v1.16b, v8.16b
            cmeq    v18.16b, v1.16b, v9.16b
            orr     v17.16b, v17.16b, v18.16b
            cmhi    v18.16b, v10.16b, v1.16b
            orr     v17.16b, v17.16b, v18.16b
            cmeq    v18.16b, v2.16b, v8.16b
            cmeq    v19.16b, v2.16b, v9.16b
            orr     v18.16b, v18.16b, v19.16b
            cmhi    v19.16b, v10.16b, v2.16b
            orr     v18.16b, v18.16b, v19.16b
            cmeq    v19.16b, v3.16b, v8.16b
            cmeq    v20.16b, v3.16b, v9.16b
            orr     v19.16b, v19.16b, v20.16b
            cmhi    v20.16b, v10.16b, v3.16b
            orr     v19.16b, v19.16b, v20.16b
            ldr     q20, [@RWD00]
            and     v16.16b, v16.16b, v20.16b
            and     v17.16b, v17.16b, v20.16b
            addp    v16.16b, v16.16b, v17.16b
            and     v17.16b, v18.16b, v20.16b
            and     v18.16b, v19.16b, v20.16b
            addp    v17.16b, v17.16b, v18.16b
            addp    v16.16b, v16.16b, v17.16b
            addp    v16.16b, v16.16b, v16.16b
            umov    x0, v16.d[0]
            str     x0, [x19, #0x28]
            add     w0, w23, #64
            str     w0, [x19, #0x20]
            mov     w24, wzr
            b       G_M000_IG109
 
G_M000_IG121:                ;; offset=0x109C
            ldr     w0, [x19, #0x20]
            str     w0, [fp, #0x268]
            b       G_M000_IG108
 
G_M000_IG122:                ;; offset=0x10A8
            sxtw    x1, w21
            movz    x0, #0x89F0
            movk    x0, #0x916 LSL #16
            movk    x0, #1 LSL #32
            bl      System.String:FastAllocateString(ptr,nint):System.String
            mov     x24, x0
            ldrsb   wzr, [x24]
            add     x4, x24, #12
            str     x4, [fp, #0x210]
            ldr     x25, [fp, #0x210]
            cbz     x25, G_M000_IG239
            orr     w4, w23, w21
            tbnz    w4, #31, G_M000_IG240
            add     x4, fp, #504
            add     x5, fp, #496
            mov     x0, x22
            mov     w1, w23
            mov     x2, x25
            mov     w3, w21
            movz    x6, #0x4DC8
            movk    x6, #0x951 LSL #16
            movk    x6, #1 LSL #32
            ldr     x6, [x6]
            blr     x6
            ldr     w0, [fp, #0x1F8]
            sub     w5, w0, w22
            ldr     x0, [fp, #0x1F0]
            sub     x0, x0, x25
            add     x0, x0, x0,  LSR #63
            asr     x6, x0, #1
            cmp     w5, w23
            bne     G_M000_IG183
 
G_M000_IG123:                ;; offset=0x1128
            str     xzr, [fp, #0x210]
 
G_M000_IG124:                ;; offset=0x112C
            str     xzr, [fp, #0x210]
            str     xzr, [fp, #0x218]
            mov     x20, x24
 
G_M000_IG125:                ;; offset=0x1138
            str     x20, [fp, #0x400]
            b       G_M000_IG25
 
G_M000_IG126:                ;; offset=0x1140
            cmp     w20, #125
            bne     G_M000_IG247
 
G_M000_IG127:                ;; offset=0x1148
            ldr     w0, [x19, #0x18]
            sub     w0, w0, #1
            str     w0, [x19, #0x18]
            b       G_M000_IG10
 
G_M000_IG128:                ;; offset=0x1158
            bl      System.Runtime.CompilerServices.RuntimeHelpers:TryEnsureSufficientExecutionStack():bool
            cbnz    w0, G_M000_IG06
            movz    x0, #0xFD18
            movk    x0, #0xA17 LSL #16
            movk    x0, #1 LSL #32
            bl      CORINFO_HELP_NEWSFAST
            mov     x19, x0
            mov     w0, #185
            movz    x1, #0xE9E8
            movk    x1, #0xA17 LSL #16
            movk    x1, #1 LSL #32
            movz    x2, #0xF0D8
            movk    x2, #0x914 LSL #16
            movk    x2, #1 LSL #32
            ldr     x2, [x2]
            blr     x2
            mov     x1, x0
            mov     x0, x19
            movz    x2, #0xCC18
            movk    x2, #0x9BE LSL #16
            movk    x2, #1 LSL #32
            ldr     x2, [x2]
            blr     x2
            mov     x0, x19
            bl      CORINFO_HELP_THROW
            brk     #0
 
G_M000_IG129:                ;; offset=0x11C0
            sub     w2, w1, #8
            cmp     w0, w2
            bgt     G_M000_IG133
 
G_M000_IG130:                ;; offset=0x11CC
            add     x2, fp, #0x3F0
            ldp     x3, xip1, [x19]
            stp     x3, xip1, [x2]
 
G_M000_IG131:                ;; offset=0x11D8
            ldr     w2, [fp, #0x3F8]
            sub     w2, w2, w0
            mov     w3, w0
            add     x3, x3, w2, UXTW
            ldr     w4, [fp, #0x3F8]
            cmp     x3, x4
            bhi     G_M000_IG245
            ldr     x3, [fp, #0x3F0]
            mov     w4, w0
            add     x3, x3, x4
            cmp     w2, #8
            blt     G_M000_IG246
            ldr     x2, [x3]
            eor     x2, x2, #0x2020202020202020
            rbit    x2, x2
            clz     x2, x2
            add     w0, w0, w2,  ASR #3
            b       G_M000_IG136
 
G_M000_IG132:                ;; offset=0x1220
            sub     w3, w2, #9
            cmp     w3, #1
            ccmp    w2, #13, z, hi
            bne     G_M000_IG137
 
G_M000_IG133:                ;; offset=0x1230
            add     w0, w0, #1
            b       G_M000_IG136
 
G_M000_IG134:                ;; offset=0x1238
            ldr     w2, [x19, #0x08]
            cmp     w0, w2
            bge     G_M000_IG137
 
G_M000_IG135:                ;; offset=0x1244
            cmp     w0, w1
            bhs     G_M000_IG248
            ldr     x2, [x19]
            ldrb    w2, [x2, w0, UXTW #2]
            cmp     w2, #32
            bne     G_M000_IG132
            b       G_M000_IG129
 
G_M000_IG136:                ;; offset=0x1260
            ldr     w2, [x19, #0x08]
            cmp     w0, w2
            blt     G_M000_IG135
 
G_M000_IG137:                ;; offset=0x126C
            str     w0, [x19, #0x1C]
            b       G_M000_IG08
 
G_M000_IG138:                ;; offset=0x1274
            ldp     x0, x1, [x19]
            mov     w2, w21
            movz    x3, #0xCED0
            movk    x3, #0x9BE LSL #16
            movk    x3, #1 LSL #32
            ldr     x3, [x3]
            blr     x3
            cbnz    w0, G_M000_IG142
 
G_M000_IG139:                ;; offset=0x1294
            ldrb    w0, [x19, #0x14]
            cbnz    w0, G_M000_IG140
            mov     x0, x19
            movz    x1, #0xCD80
            movk    x1, #0x9BE LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
 
G_M000_IG140:                ;; offset=0x12B4
            mov     w0, #1
            strb    w0, [x19, #0x15]
            ldp     q1, q0, [fp, #0x3D0]
            ldp     q3, q2, [fp, #0x3B0]
            b       G_M000_IG58
 
G_M000_IG141:                ;; offset=0x12C8
            add     w2, w2, #1
            b       G_M000_IG36
 
G_M000_IG142:                ;; offset=0x12D0
            ldp     q1, q0, [fp, #0x3D0]
            ldp     q3, q2, [fp, #0x3B0]
            b       G_M000_IG58
 
G_M000_IG143:                ;; offset=0x12DC
            ldp     x0, x1, [x19]
            mov     w2, w22
            movz    x3, #0xCED0
            movk    x3, #0x9BE LSL #16
            movk    x3, #1 LSL #32
            ldr     x3, [x3]
            blr     x3
            cbnz    w0, G_M000_IG146
 
G_M000_IG144:                ;; offset=0x12FC
            ldrb    w0, [x19, #0x14]
            cbnz    w0, G_M000_IG145
            mov     x0, x19
            movz    x1, #0xCD80
            movk    x1, #0x9BE LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
 
G_M000_IG145:                ;; offset=0x131C
            mov     w0, #1
            strb    w0, [x19, #0x15]
            ldp     q1, q0, [fp, #0x380]
            ldp     q3, q2, [fp, #0x360]
            b       G_M000_IG73
 
G_M000_IG146:                ;; offset=0x1330
            ldp     q1, q0, [fp, #0x380]
            ldp     q3, q2, [fp, #0x360]
            b       G_M000_IG73
 
G_M000_IG147:                ;; offset=0x133C
            cmp     w22, #32
            bge     G_M000_IG62
 
G_M000_IG148:                ;; offset=0x1344
            ldr     w0, [fp, #0x3A8]
            sub     w0, w0, #1
            str     w0, [x19, #0x1C]
            mov     x0, x19
            movz    x1, #0xCD80
            movk    x1, #0x9BE LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
            b       G_M000_IG62
 
G_M000_IG149:                ;; offset=0x136C
            ldr     w0, [fp, #0x3A8]
            str     w0, [x19, #0x1C]
            mov     x0, x19
            movz    x1, #0xCD80
            movk    x1, #0x9BE LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
            mov     x20, xzr
            mov     w22, wzr
            b       G_M000_IG68
 
G_M000_IG150:                ;; offset=0x1398
            ldr     x4, [x19]
            add     w5, w0, #2
            ldrb    w4, [x4, w5, UXTW #2]
            cmp     w4, #32
            ble     G_M000_IG69
            add     w1, w0, #2
            str     w1, [x19, #0x1C]
            b       G_M000_IG37
 
G_M000_IG151:                ;; offset=0x13B8
            ldr     w0, [x19, #0x1C]
            cmp     w0, w1
            bhs     G_M000_IG152
            cmp     w0, w1
            bhs     G_M000_IG248
            ldr     x2, [x19]
            ldrb    w2, [x2, w0, UXTW #2]
            cmp     w2, #32
            ble     G_M000_IG159
 
G_M000_IG152:                ;; offset=0x13DC
            mov     x0, x19
            mov     w1, #58
            movz    x2, #0xCD68
            movk    x2, #0x9BE LSL #16
            movk    x2, #1 LSL #32
            ldr     x2, [x2]
            blr     x2
            cbnz    w0, G_M000_IG161
            b       G_M000_IG160
 
G_M000_IG153:                ;; offset=0x1400
            cmp     w0, w1
            bhs     G_M000_IG248
            ldr     x2, [x19]
            ldrb    w2, [x2, w0, UXTW #2]
            cmp     w2, #32
            bne     G_M000_IG156
            sub     w2, w1, #8
            cmp     w0, w2
            bgt     G_M000_IG157
 
G_M000_IG154:                ;; offset=0x1424
            add     x2, fp, #848
            ldp     x3, xip1, [x19]
            stp     x3, xip1, [x2]
 
G_M000_IG155:                ;; offset=0x1430
            ldr     w2, [fp, #0x358]
            sub     w2, w2, w0
            mov     w3, w0
            add     x3, x3, w2, UXTW
            ldr     w4, [fp, #0x358]
            cmp     x3, x4
            bhi     G_M000_IG245
            ldr     x3, [fp, #0x350]
            mov     w4, w0
            add     x3, x3, x4
            cmp     w2, #8
            blt     G_M000_IG246
            ldr     x2, [x3]
            eor     x2, x2, #0x2020202020202020
            rbit    x2, x2
            clz     x2, x2
            add     w0, w0, w2,  ASR #3
            b       G_M000_IG159
 
G_M000_IG156:                ;; offset=0x1478
            sub     w3, w2, #9
            cmp     w3, #1
            ccmp    w2, #13, z, hi
            bne     G_M000_IG158
 
G_M000_IG157:                ;; offset=0x1488
            add     w0, w0, #1
            b       G_M000_IG159
 
G_M000_IG158:                ;; offset=0x1490
            str     w0, [x19, #0x1C]
            b       G_M000_IG152
 
G_M000_IG159:                ;; offset=0x1498
            ldr     w2, [x19, #0x08]
            cmp     w0, w2
            blt     G_M000_IG153
            b       G_M000_IG158
 
G_M000_IG160:                ;; offset=0x14A8
            mov     x0, x19
            movz    x1, #0xCD80
            movk    x1, #0x9BE LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
 
G_M000_IG161:                ;; offset=0x14C0
            ldr     w0, [x19, #0x1C]
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bhs     G_M000_IG37
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bhs     G_M000_IG248
            ldr     x1, [x19]
            ldrb    w1, [x1, w0, UXTW #2]
            cmp     w1, #32
            ble     G_M000_IG168
            b       G_M000_IG37
 
G_M000_IG162:                ;; offset=0x14F0
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bhs     G_M000_IG248
            ldr     x1, [x19]
            ldrb    w1, [x1, w0, UXTW #2]
            cmp     w1, #32
            bne     G_M000_IG165
            ldr     w1, [x19, #0x08]
            sub     w1, w1, #8
            cmp     w0, w1
            bgt     G_M000_IG166
 
G_M000_IG163:                ;; offset=0x151C
            add     x1, fp, #832
            ldp     x2, xip1, [x19]
            stp     x2, xip1, [x1]
 
G_M000_IG164:                ;; offset=0x1528
            ldr     w1, [fp, #0x348]
            sub     w1, w1, w0
            mov     w2, w0
            add     x2, x2, w1, UXTW
            ldr     w3, [fp, #0x348]
            cmp     x2, x3
            bhi     G_M000_IG245
            ldr     x2, [fp, #0x340]
            mov     w3, w0
            add     x2, x2, x3
            cmp     w1, #8
            blt     G_M000_IG246
            ldr     x1, [x2]
            eor     x1, x1, #0x2020202020202020
            rbit    x1, x1
            clz     x1, x1
            add     w0, w0, w1,  ASR #3
            b       G_M000_IG168
 
G_M000_IG165:                ;; offset=0x1570
            sub     w2, w1, #9
            cmp     w2, #1
            ccmp    w1, #13, z, hi
            bne     G_M000_IG167
 
G_M000_IG166:                ;; offset=0x1580
            add     w0, w0, #1
            b       G_M000_IG168
 
G_M000_IG167:                ;; offset=0x1588
            str     w0, [x19, #0x1C]
            b       G_M000_IG37
 
G_M000_IG168:                ;; offset=0x1590
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            blt     G_M000_IG162
            b       G_M000_IG167
 
G_M000_IG169:                ;; offset=0x15A0
            mov     x0, x20
            mov     w1, w22
            movz    x2, #0xFD8
            movk    x2, #65 LSL #16
            movk    x2, #1 LSL #32
            mov     w3, #7
            movz    x4, #0xCCD8
            movk    x4, #0x9BE LSL #16
            movk    x4, #1 LSL #32
            ldr     x4, [x4]
            blr     x4
            sxtw    w23, w0
            b       G_M000_IG39
 
G_M000_IG170:                ;; offset=0x15D4
            ldr     w0, [x19, #0x1C]
            add     w0, w0, #4
            str     w0, [x19, #0x1C]
            mov     x20, xzr
            b       G_M000_IG125
 
G_M000_IG171:                ;; offset=0x15E8
            mov     x0, x19
            movz    x1, #0xCD80
            movk    x1, #0x9BE LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
            b       G_M000_IG107
 
G_M000_IG172:                ;; offset=0x1604
            ldp     x0, x1, [x19]
            mov     w2, w23
            movz    x3, #0xCED0
            movk    x3, #0x9BE LSL #16
            movk    x3, #1 LSL #32
            ldr     x3, [x3]
            blr     x3
            cbnz    w0, G_M000_IG175
 
G_M000_IG173:                ;; offset=0x1624
            ldrb    w0, [x19, #0x14]
            cbnz    w0, G_M000_IG174
            mov     x0, x19
            movz    x1, #0xCD80
            movk    x1, #0x9BE LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
 
G_M000_IG174:                ;; offset=0x1644
            mov     w0, #1
            strb    w0, [x19, #0x15]
            ldp     q1, q0, [fp, #0x240]
            ldp     q3, q2, [fp, #0x220]
            b       G_M000_IG120
 
G_M000_IG175:                ;; offset=0x1658
            ldp     q1, q0, [fp, #0x240]
            ldp     q3, q2, [fp, #0x220]
            b       G_M000_IG120
 
G_M000_IG176:                ;; offset=0x1664
            cmp     w23, #92
            bne     G_M000_IG178
 
G_M000_IG177:                ;; offset=0x166C
            mov     w21, #1
            ldp     x0, x1, [x19]
            add     x2, fp, #616
            add     x3, fp, #608
            movz    x4, #0xD1B8
            movk    x4, #0x9BE LSL #16
            movk    x4, #1 LSL #32
            ldr     x4, [x4]
            blr     x4
            cbz     w0, G_M000_IG179
            b       G_M000_IG108
 
G_M000_IG178:                ;; offset=0x1698
            cmp     w23, #32
            bge     G_M000_IG108
 
G_M000_IG179:                ;; offset=0x16A0
            ldr     w0, [fp, #0x268]
            sub     w0, w0, #1
            str     w0, [x19, #0x1C]
            mov     x0, x19
            movz    x1, #0xCD80
            movk    x1, #0x9BE LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
            b       G_M000_IG108
 
G_M000_IG180:                ;; offset=0x16C8
            ldr     w0, [fp, #0x268]
            str     w0, [x19, #0x1C]
            mov     x0, x19
            movz    x1, #0xCD80
            movk    x1, #0x9BE LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
            mov     x22, xzr
            mov     w23, wzr
            b       G_M000_IG114
 
G_M000_IG181:                ;; offset=0x16F4
            mov     x22, #1
            b       G_M000_IG115
 
G_M000_IG182:                ;; offset=0x16FC
            mov     x0, x20
            mov     x1, x22
            mov     w2, w23
            movz    x4, #0x69E8
            movk    x4, #0xA3A LSL #16
            movk    x4, #1 LSL #32
            ldr     x4, [x4]
            blr     x4
            add     w21, w0, w21
            tbz     w21, #31, G_M000_IG116
            b       G_M000_IG242
 
G_M000_IG183:                ;; offset=0x1728
            mov     x0, x20
            mov     x1, x22
            mov     w2, w23
            mov     x3, x25
            mov     w4, w21
            mov     w7, #1
            movz    x8, #0x6550
            movk    x8, #0xA3A LSL #16
            movk    x8, #1 LSL #32
            ldr     x8, [x8]
            blr     x8
            b       G_M000_IG123
 
G_M000_IG184:                ;; offset=0x1758
            ldr     x1, [x19]
            ldr     w2, [x19, #0x08]
            ldr     w0, [x19, #0x1C]
            sub     w0, w0, w20
            mov     w3, w20
            add     x3, x3, w0, UXTW
            cmp     x3, w2, UXTW
            bhi     G_M000_IG245
            mov     w2, w20
            add     x1, x1, x2
            mov     w2, w0
            add     x0, fp, #624
            mov     x3, xzr
            movz    x4, #0xD248
            movk    x4, #0x9BE LSL #16
            movk    x4, #1 LSL #32
            ldr     x4, [x4]
            blr     x4
            add     x0, fp, #624
            movz    x1, #0x76D8
            movk    x1, #0x9BE LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
            add     x0, fp, #624
            movz    x1, #0xD260
            movk    x1, #0x9BE LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
            mov     x20, x0
            b       G_M000_IG125
 
G_M000_IG185:                ;; offset=0x17D8
            mov     w21, #1
            b       G_M000_IG55
 
G_M000_IG186:                ;; offset=0x17E0
            mov     x0, x20
            mov     w1, w22
            movz    x2, #0x1008
            movk    x2, #65 LSL #16
            movk    x2, #1 LSL #32
            mov     w3, #12
            movz    x4, #0xCCD8
            movk    x4, #0x9BE LSL #16
            movk    x4, #1 LSL #32
            ldr     x4, [x4]
            blr     x4
            sxtw    w21, w0
            b       G_M000_IG42
 
G_M000_IG187:                ;; offset=0x1814
            ldr     w1, [x19, #0x1C]
            add     w1, w1, #4
            str     w1, [x19, #0x1C]
            mov     w1, #1
            b       G_M000_IG94
 
G_M000_IG188:                ;; offset=0x1828
            mov     x22, #1
            b       G_M000_IG96
 
G_M000_IG189:                ;; offset=0x1830
            mov     x0, x20
            mov     x1, x22
            mov     w2, w21
            movz    x4, #0x69E8
            movk    x4, #0xA3A LSL #16
            movk    x4, #1 LSL #32
            ldr     x4, [x4]
            blr     x4
            add     w23, w0, w23
            tbz     w23, #31, G_M000_IG97
            b       G_M000_IG242
 
G_M000_IG190:                ;; offset=0x185C
            mov     x0, x20
            mov     x1, x22
            mov     w2, w21
            mov     x3, x25
            mov     w4, w23
            mov     w7, #1
            movz    x8, #0x6550
            movk    x8, #0xA3A LSL #16
            movk    x8, #1 LSL #32
            ldr     x8, [x8]
            blr     x8
            b       G_M000_IG99
 
G_M000_IG191:                ;; offset=0x188C
            ldr     x1, [x19]
            ldr     w2, [x19, #0x08]
            ldr     w0, [x19, #0x1C]
            sub     w0, w0, w20
            mov     w3, w20
            add     x3, x3, w0, UXTW
            cmp     x3, w2, UXTW
            bhi     G_M000_IG245
            mov     w2, w20
            add     x1, x1, x2
            mov     w2, w0
            add     x0, fp, #280
            mov     x3, xzr
            movz    x4, #0xD248
            movk    x4, #0x9BE LSL #16
            movk    x4, #1 LSL #32
            ldr     x4, [x4]
            blr     x4
            add     x0, fp, #280
            movz    x1, #0x76D8
            movk    x1, #0x9BE LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
            add     x0, fp, #280
            movz    x1, #0xD260
            movk    x1, #0x9BE LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
            mov     x24, x0
            b       G_M000_IG102
 
G_M000_IG192:                ;; offset=0x190C
            mov     x24, xzr
            b       G_M000_IG102
 
G_M000_IG193:                ;; offset=0x1914
            sub     w2, w1, #8
            cmp     w0, w2
            bgt     G_M000_IG197
 
G_M000_IG194:                ;; offset=0x1920
            ldp     x2, x3, [x19]
            stp     x2, x3, [fp, #0xD8]
 
G_M000_IG195:                ;; offset=0x1928
            ldr     w2, [fp, #0xE0]
            sub     w2, w2, w0
            mov     w3, w0
            add     x3, x3, w2, UXTW
            ldr     w4, [fp, #0xE0]
            cmp     x3, x4
            bhi     G_M000_IG245
            ldr     x3, [fp, #0xD8]
            mov     w4, w0
            add     x3, x3, x4
            cmp     w2, #8
            blt     G_M000_IG246
            ldr     x2, [x3]
            eor     x2, x2, #0x2020202020202020
            rbit    x2, x2
            clz     x2, x2
            add     w0, w0, w2,  ASR #3
            b       G_M000_IG200
 
G_M000_IG196:                ;; offset=0x1970
            sub     w3, w2, #9
            cmp     w3, #1
            ccmp    w2, #13, z, hi
            bne     G_M000_IG201
 
G_M000_IG197:                ;; offset=0x1980
            add     w0, w0, #1
            b       G_M000_IG200
 
G_M000_IG198:                ;; offset=0x1988
            ldr     w2, [x19, #0x08]
            cmp     w0, w2
            bge     G_M000_IG201
 
G_M000_IG199:                ;; offset=0x1994
            cmp     w0, w1
            bhs     G_M000_IG248
            ldr     x2, [x19]
            ldrb    w2, [x2, w0, UXTW #2]
            cmp     w2, #32
            bne     G_M000_IG196
            b       G_M000_IG193
 
G_M000_IG200:                ;; offset=0x19B0
            ldr     w2, [x19, #0x08]
            cmp     w0, w2
            blt     G_M000_IG199
 
G_M000_IG201:                ;; offset=0x19BC
            str     w0, [x19, #0x1C]
            b       G_M000_IG45
 
G_M000_IG202:                ;; offset=0x19C4
            mov     x0, x19
            movz    x1, #0xCD80
            movk    x1, #0x9BE LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
            b       G_M000_IG46
 
G_M000_IG203:                ;; offset=0x19E0
            mov     x0, x19
            movz    x1, #0xCF30
            movk    x1, #0x9BE LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
            b       G_M000_IG25
 
G_M000_IG204:                ;; offset=0x19FC
            cmp     w20, #45
            beq     G_M000_IG219
            b       G_M000_IG218
 
G_M000_IG205:                ;; offset=0x1A08
            ldp     x0, x1, [x19]
            mov     w2, w20
            movz    x3, #0xCED0
            movk    x3, #0x9BE LSL #16
            movk    x3, #1 LSL #32
            ldr     x3, [x3]
            blr     x3
            cbnz    w0, G_M000_IG208
 
G_M000_IG206:                ;; offset=0x1A28
            ldrb    w0, [x19, #0x14]
            cbnz    w0, G_M000_IG207
            mov     x0, x19
            movz    x1, #0xCD80
            movk    x1, #0x9BE LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
 
G_M000_IG207:                ;; offset=0x1A48
            mov     w0, #1
            strb    w0, [x19, #0x15]
            ldp     q1, q0, [fp, #0xA0]
            ldp     q3, q2, [fp, #0x80]
            b       G_M000_IG15
 
G_M000_IG208:                ;; offset=0x1A5C
            ldp     q1, q0, [fp, #0xA0]
            ldp     q3, q2, [fp, #0x80]
            b       G_M000_IG15
 
G_M000_IG209:                ;; offset=0x1A68
            ldp     x0, x1, [x19]
            mov     w2, w21
            movz    x3, #0xCED0
            movk    x3, #0x9BE LSL #16
            movk    x3, #1 LSL #32
            ldr     x3, [x3]
            blr     x3
            cbnz    w0, G_M000_IG212
 
G_M000_IG210:                ;; offset=0x1A88
            ldrb    w0, [x19, #0x14]
            cbnz    w0, G_M000_IG211
            mov     x0, x19
            movz    x1, #0xCD80
            movk    x1, #0x9BE LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
 
G_M000_IG211:                ;; offset=0x1AA8
            mov     w0, #1
            strb    w0, [x19, #0x15]
            ldp     q1, q0, [fp, #0x50]
            ldp     q3, q2, [fp, #0x30]
            b       G_M000_IG80
 
G_M000_IG212:                ;; offset=0x1ABC
            ldp     q1, q0, [fp, #0x50]
            ldp     q3, q2, [fp, #0x30]
            b       G_M000_IG80
 
G_M000_IG213:                ;; offset=0x1AC8
            cmp     w21, #32
            bge     G_M000_IG19
 
G_M000_IG214:                ;; offset=0x1AD0
            ldr     w0, [fp, #0x78]
            sub     w0, w0, #1
            str     w0, [x19, #0x1C]
            mov     x0, x19
            movz    x1, #0xCD80
            movk    x1, #0x9BE LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
            b       G_M000_IG19
 
G_M000_IG215:                ;; offset=0x1AF8
            ldr     w0, [fp, #0x78]
            str     w0, [x19, #0x1C]
            b       G_M000_IG218
 
G_M000_IG216:                ;; offset=0x1B04
            ldp     x0, x1, [x19]
            stp     x0, x1, [fp, #0xC8]
 
G_M000_IG217:                ;; offset=0x1B0C
            ldr     w0, [x19, #0x1C]
            ldr     w1, [fp, #0xD0]
            sub     w1, w1, w0
            mov     w2, w0
            add     x2, x2, w1, UXTW
            ldr     w3, [fp, #0xD0]
            cmp     x2, x3
            bhi     G_M000_IG245
            ldr     x2, [fp, #0xC8]
            mov     w0, w0
            add     x0, x2, x0
            cmp     w1, #4
            blt     G_M000_IG218
            movz    x1, #0xCD68
            movk    x1, #0x576 LSL #16
            movk    x1, #1 LSL #32
            ldr     w0, [x0]
            ldr     w1, [x1]
            cmp     w0, w1
            cset    x0, eq
            cbnz    w0, G_M000_IG90
 
G_M000_IG218:                ;; offset=0x1B60
            mov     x0, x19
            movz    x1, #0xCD80
            movk    x1, #0x9BE LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
            b       G_M000_IG25
 
G_M000_IG219:                ;; offset=0x1B7C
            mov     x0, x19
            movz    x1, #0xCF78
            movk    x1, #0x9BE LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
            b       G_M000_IG25
 
G_M000_IG220:                ;; offset=0x1B98
            ldr     w1, [x19, #0x08]
            sub     w1, w1, #8
            cmp     w0, w1
            bgt     G_M000_IG224
 
G_M000_IG221:                ;; offset=0x1BA8
            ldp     x1, x2, [x19]
            stp     x1, x2, [fp, #0x20]
 
G_M000_IG222:                ;; offset=0x1BB0
            ldr     w1, [fp, #0x28]
            sub     w1, w1, w0
            mov     w2, w0
            add     x2, x2, w1, UXTW
            ldr     w3, [fp, #0x28]
            cmp     x2, x3
            bhi     G_M000_IG245
            ldr     x2, [fp, #0x20]
            mov     w3, w0
            add     x2, x2, x3
            cmp     w1, #8
            blt     G_M000_IG246
            ldr     x1, [x2]
            eor     x1, x1, #0x2020202020202020
            rbit    x1, x1
            clz     x1, x1
            add     w0, w0, w1,  ASR #3
            b       G_M000_IG227
 
G_M000_IG223:                ;; offset=0x1BF8
            sub     w2, w1, #9
            cmp     w2, #1
            ccmp    w1, #13, z, hi
            bne     G_M000_IG228
 
G_M000_IG224:                ;; offset=0x1C08
            add     w0, w0, #1
            b       G_M000_IG227
 
G_M000_IG225:                ;; offset=0x1C10
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bge     G_M000_IG228
 
G_M000_IG226:                ;; offset=0x1C1C
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bhs     G_M000_IG248
            ldr     x1, [x19]
            ldrb    w1, [x1, w0, UXTW #2]
            cmp     w1, #32
            bne     G_M000_IG223
            b       G_M000_IG220
 
G_M000_IG227:                ;; offset=0x1C3C
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            blt     G_M000_IG226
 
G_M000_IG228:                ;; offset=0x1C48
            str     w0, [x19, #0x1C]
            b       G_M000_IG27
 
G_M000_IG229:                ;; offset=0x1C50
            mov     x0, x19
            movz    x1, #0xCD80
            movk    x1, #0x9BE LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
            b       G_M000_IG28
 
G_M000_IG230:                ;; offset=0x1C6C
            ldr     w1, [x19, #0x08]
            sub     w1, w1, #8
            cmp     w0, w1
            bgt     G_M000_IG234
 
G_M000_IG231:                ;; offset=0x1C7C
            ldp     x1, x2, [x19]
            stp     x1, x2, [fp, #0x10]
 
G_M000_IG232:                ;; offset=0x1C84
            sxtw    w1, w0
            ldr     w2, [fp, #0x18]
            sub     w2, w2, w1
            mov     w1, w1
            add     x1, x1, w2, UXTW
            ldr     w3, [fp, #0x18]
            cmp     x1, x3
            bhi     G_M000_IG245
            ldr     x1, [fp, #0x10]
            mov     w3, w0
            add     x1, x1, x3
            cmp     w2, #8
            blt     G_M000_IG246
            ldr     x1, [x1]
            eor     x1, x1, #0x2020202020202020
            rbit    x1, x1
            clz     x1, x1
            add     w0, w0, w1,  ASR #3
            b       G_M000_IG237
 
G_M000_IG233:                ;; offset=0x1CD0
            sub     w2, w1, #9
            cmp     w2, #1
            ccmp    w1, #13, z, hi
            bne     G_M000_IG238
 
G_M000_IG234:                ;; offset=0x1CE0
            add     w0, w0, #1
            b       G_M000_IG237
 
G_M000_IG235:                ;; offset=0x1CE8
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bge     G_M000_IG238
 
G_M000_IG236:                ;; offset=0x1CF4
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bhs     G_M000_IG248
            ldr     x1, [x19]
            ldrb    w1, [x1, w0, UXTW #2]
            cmp     w1, #32
            bne     G_M000_IG233
            b       G_M000_IG230
 
G_M000_IG237:                ;; offset=0x1D14
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            blt     G_M000_IG236
 
G_M000_IG238:                ;; offset=0x1D20
            str     w0, [x19, #0x1C]
            b       G_M000_IG31
 
G_M000_IG239:                ;; offset=0x1D28
            mov     w0, #14
            mov     w1, #49
            movz    x2, #0x6538
            movk    x2, #0xA3A LSL #16
            movk    x2, #1 LSL #32
            ldr     x2, [x2]
            blr     x2
            brk     #0
 
G_M000_IG240:                ;; offset=0x1D48
            mov     w0, #16
            mov     w1, #13
            movz    x2, #0xE1A8
            movk    x2, #0xA24 LSL #16
            movk    x2, #1 LSL #32
            ldr     x2, [x2]
            blr     x2
            brk     #0
 
G_M000_IG241:                ;; offset=0x1D68
            mov     w0, #10
            mov     w1, #49
            movz    x2, #0x6538
            movk    x2, #0xA3A LSL #16
            movk    x2, #1 LSL #32
            ldr     x2, [x2]
            blr     x2
            brk     #0
 
G_M000_IG242:                ;; offset=0x1D88
            movz    x0, #0x6A00
            movk    x0, #0xA3A LSL #16
            movk    x0, #1 LSL #32
            ldr     x0, [x0]
            blr     x0
            brk     #0
 
G_M000_IG243:                ;; offset=0x1DA0
            mov     w0, #14
            mov     w1, #49
            movz    x2, #0x6538
            movk    x2, #0xA3A LSL #16
            movk    x2, #1 LSL #32
            ldr     x2, [x2]
            blr     x2
            brk     #0
 
G_M000_IG244:                ;; offset=0x1DC0
            mov     w0, #16
            mov     w1, #13
            movz    x2, #0xE1A8
            movk    x2, #0xA24 LSL #16
            movk    x2, #1 LSL #32
            ldr     x2, [x2]
            blr     x2
            brk     #0
 
G_M000_IG245:                ;; offset=0x1DE0
            movz    x0, #0x7750
            movk    x0, #0x951 LSL #16
            movk    x0, #1 LSL #32
            ldr     x0, [x0]
            blr     x0
            brk     #0
 
G_M000_IG246:                ;; offset=0x1DF8
            mov     w0, #40
            movz    x1, #0xF210
            movk    x1, #0x914 LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
            brk     #0
 
G_M000_IG247:                ;; offset=0x1E14
            mov     x0, x19
            movz    x1, #0xCD80
            movk    x1, #0x9BE LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
            b       G_M000_IG127
 
G_M000_IG248:                ;; offset=0x1E30
            bl      CORINFO_HELP_RNGCHKFAIL
            brk     #0
 
RWD00  	dq	8040201008040201h, 8040201008040201h

; Total bytes of code 7736

