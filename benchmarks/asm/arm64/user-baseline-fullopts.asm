; Assembly listing for method PocoFastContext:__SimdJsonRead9(byref):ProjectionBenchmarks.Models.TwitterUser (FullOpts)
; Emitting BLENDED_CODE for generic ARM64 on Apple
; FullOpts code
; optimized code
; fp based frame
; fully interruptible
; No PGO data
; 13 inlinees with PGO data; 33 single block inlinees; 17 inlinees without PGO data

G_M000_IG01:                ;; offset=0x0000
            stp     fp, lr, [sp, #-0xE0]!
            stp     d8, d9, [sp, #0x70]
            stp     d10, d11, [sp, #0x80]
            stp     d12, d13, [sp, #0x90]
            stp     d14, d15, [sp, #0xA0]
            stp     x19, x20, [sp, #0xB0]
            stp     x21, x22, [sp, #0xC0]
            stp     x23, x24, [sp, #0xD0]
            mov     fp, sp
            add     x9, fp, #24
            movi    v16.16b, #0
            stp     q16, q16, [x9]
            stp     q16, q16, [x9, #0x20]
            stp     xzr, xzr, [x9, #0x40]
            str     xzr, [x9, #0x50]
            mov     x19, x0
 
G_M000_IG02:                ;; offset=0x0040
            mov     x0, x19
            movz    x1, #0x5B30
            movk    x1, #0xC93 LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
            cbnz    w0, G_M000_IG20
 
G_M000_IG03:                ;; offset=0x005C
            ldp     w1, w0, [x19, #0x10]
            cmp     w0, w1
            bge     G_M000_IG04
            ldr     w20, [x19, #0x18]
            ldr     w0, [x19, #0x08]
            cmp     w20, w0
            bhs     G_M000_IG04
            sxtw    w0, w20
            ldr     x1, [x19]
            ldrb    w0, [x1, w0, UXTW #2]
            cmp     w0, #123
            beq     G_M000_IG05
 
G_M000_IG04:                ;; offset=0x008C
            mov     x0, x19
            movz    x1, #0x59C8
            movk    x1, #0xC93 LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
            b       G_M000_IG06
            align   [0 bytes for IG23]
            align   [0 bytes]
            align   [0 bytes]
            align   [0 bytes]
 
G_M000_IG05:                ;; offset=0x00A8
            add     w0, w20, #1
            str     w0, [x19, #0x18]
 
G_M000_IG06:                ;; offset=0x00B0
            ldr     w0, [x19, #0x14]
            cmp     w0, #64
            blt     G_M000_IG07
            bl      System.Runtime.CompilerServices.RuntimeHelpers:TryEnsureSufficientExecutionStack():bool
            cbz     w0, G_M000_IG90
 
G_M000_IG07:                ;; offset=0x00C4
            ldr     w0, [x19, #0x14]
            add     w0, w0, #1
            str     w0, [x19, #0x14]
            movz    x0, #0xC6F0
            movk    x0, #0xC5E LSL #16
            movk    x0, #1 LSL #32
            bl      CORINFO_HELP_NEWSFAST
            mov     x20, x0
            ldr     w0, [x19, #0x18]
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bhs     G_M000_IG17
            ldr     x2, [x19]
            ldrb    w3, [x2, w0, UXTW #2]
            cmp     w3, #32
            bgt     G_M000_IG17
 
G_M000_IG08:                ;; offset=0x0104
            ldr     w3, [x19, #0x08]
            cmp     w0, w3
            bge     G_M000_IG16
            b       G_M000_IG14
 
G_M000_IG09:                ;; offset=0x0114
            sub     w3, w1, #8
            cmp     w0, w3
            ble     G_M000_IG11
 
G_M000_IG10:                ;; offset=0x0120
            add     w0, w0, #1
            b       G_M000_IG13
 
G_M000_IG11:                ;; offset=0x0128
            ldp     x3, x4, [x19]
            stp     x3, x4, [fp, #0x58]
 
G_M000_IG12:                ;; offset=0x0130
            ldr     w3, [fp, #0x60]
            sub     w3, w3, w0
            mov     w4, w0
            add     x4, x4, w3, UXTW
            ldr     w5, [fp, #0x60]
            cmp     x4, x5
            bhi     G_M000_IG91
            ldr     x4, [fp, #0x58]
            mov     w5, w0
            add     x4, x4, x5
            cmp     w3, #8
            blt     G_M000_IG92
            ldr     x3, [x4]
            eor     x3, x3, #0x2020202020202020
            rbit    x3, x3
            clz     x3, x3
            add     w0, w0, w3,  ASR #3
 
G_M000_IG13:                ;; offset=0x0174
            ldr     w3, [x19, #0x08]
            cmp     w0, w3
            bge     G_M000_IG16
 
G_M000_IG14:                ;; offset=0x0180
            cmp     w0, w1
            bhs     G_M000_IG93
            ldrb    w3, [x2, w0, UXTW #2]
            cmp     w3, #32
            beq     G_M000_IG09
 
G_M000_IG15:                ;; offset=0x0194
            sub     w4, w3, #9
            cmp     w4, #1
            ccmp    w3, #13, z, hi
            beq     G_M000_IG10
 
G_M000_IG16:                ;; offset=0x01A4
            str     w0, [x19, #0x18]
 
G_M000_IG17:                ;; offset=0x01A8
            ldr     w21, [x19, #0x18]
            ldr     w0, [x19, #0x08]
            cmp     w21, w0
            bhs     G_M000_IG31
            sxtw    w0, w21
            ldr     x1, [x19]
            ldrb    w0, [x1, w0, UXTW #2]
            cmp     w0, #125
            bne     G_M000_IG31
            add     w0, w21, #1
            str     w0, [x19, #0x18]
            ldr     w0, [x19, #0x14]
            sub     w0, w0, #1
            str     w0, [x19, #0x14]
 
G_M000_IG18:                ;; offset=0x01E0
            mov     x0, x20
 
G_M000_IG19:                ;; offset=0x01E4
            ldp     x23, x24, [sp, #0xD0]
            ldp     x21, x22, [sp, #0xC0]
            ldp     x19, x20, [sp, #0xB0]
            ldp     d14, d15, [sp, #0xA0]
            ldp     d12, d13, [sp, #0x90]
            ldp     d10, d11, [sp, #0x80]
            ldp     d8, d9, [sp, #0x70]
            ldp     fp, lr, [sp], #0xE0
            ret     lr
 
G_M000_IG20:                ;; offset=0x0208
            mov     x0, xzr
 
G_M000_IG21:                ;; offset=0x020C
            ldp     x23, x24, [sp, #0xD0]
            ldp     x21, x22, [sp, #0xC0]
            ldp     x19, x20, [sp, #0xB0]
            ldp     d14, d15, [sp, #0xA0]
            ldp     d12, d13, [sp, #0x90]
            ldp     d10, d11, [sp, #0x80]
            ldp     d8, d9, [sp, #0x70]
            ldp     fp, lr, [sp], #0xE0
            ret     lr
 
G_M000_IG22:                ;; offset=0x0230
 
G_M000_IG23:                ;; offset=0x0230
            sub     w1, w1, #8
            cmp     w0, w1
            ble     G_M000_IG25
 
G_M000_IG24:                ;; offset=0x023C
            add     w0, w0, #1
            b       G_M000_IG27
 
G_M000_IG25:                ;; offset=0x0244
            ldp     x1, x2, [x19]
            stp     x1, x2, [fp, #0x18]
 
G_M000_IG26:                ;; offset=0x024C
            ldr     w1, [fp, #0x20]
            sub     w2, w1, w0
            mov     w3, w0
            add     x3, x3, w2, UXTW
            cmp     x3, w1, UXTW
            bhi     G_M000_IG91
            ldr     x1, [fp, #0x18]
            mov     w3, w0
            add     x1, x1, x3
            cmp     w2, #8
            blt     G_M000_IG92
            ldr     x1, [x1]
            eor     x1, x1, #0x2020202020202020
            rbit    x1, x1
            clz     x1, x1
            add     w0, w0, w1,  ASR #3
 
G_M000_IG27:                ;; offset=0x028C
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bge     G_M000_IG30
 
G_M000_IG28:                ;; offset=0x0298
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bhs     G_M000_IG93
            ldr     x2, [x19]
            ldrb    w2, [x2, w0, UXTW #2]
            cmp     w2, #32
            beq     G_M000_IG23
 
G_M000_IG29:                ;; offset=0x02B4
            sub     w1, w2, #9
            cmp     w1, #1
            ccmp    w2, #13, z, hi
            beq     G_M000_IG24
 
G_M000_IG30:                ;; offset=0x02C4
            str     w0, [x19, #0x18]
 
G_M000_IG31:                ;; offset=0x02C8
            ldr     x0, [x19]
            mov     x21, x0
            ldr     w1, [x19, #0x18]
            ldr     w2, [x19, #0x08]
            cmp     w1, w2
            bhs     G_M000_IG36
 
G_M000_IG32:                ;; offset=0x02E0
            ldrb    w2, [x21, w1, SXTW #2]
            cmp     w2, #34
            bne     G_M000_IG36
            add     w22, w1, #1
            ldr     w1, [x19, #0x1C]
            sub     w1, w22, w1
            add     w23, w1, #64
            cmp     w23, #64
            blo     G_M000_IG34
            ldr     w1, [x19, #0x08]
            sub     w1, w1, #64
            cmp     w22, w1
            bgt     G_M000_IG34
            mov     x1, x0
            sxtw    x2, w22
            ldr     q8, [x1, x2]
            add     w2, w22, #16
            sxtw    x2, w2
            ldr     q9, [x1, x2]
            add     w2, w22, #32
            sxtw    x2, w2
            ldr     q10, [x1, x2]
            add     w2, w22, #48
            sxtw    x2, w2
            ldr     q11, [x1, x2]
            orr     v0.16b, v8.16b, v9.16b
            orr     v1.16b, v10.16b, v11.16b
            orr     v0.16b, v0.16b, v1.16b
            umaxv   b0, v0.16b
            umov    w1, v0.b[0]
            cmp     w1, #128
            blt     G_M000_IG33
            ldr     x1, [x19, #0x08]
            mov     w2, w22
            mov     v0.16b, v8.16b
            mov     v1.16b, v9.16b
            mov     v2.16b, v10.16b
            mov     v3.16b, v11.16b
            movz    x3, #0x5B60
            movk    x3, #0xC93 LSL #16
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
            cbnz    w0, G_M000_IG33
            mov     x0, x19
            movz    x1, #0x59C8
            movk    x1, #0xC93 LSL #16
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
 
G_M000_IG33:                ;; offset=0x03E8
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
            umov    x1, v16.d[0]
            str     x1, [x19, #0x20]
            add     w1, w22, #64
            str     w1, [x19, #0x1C]
            mov     w23, wzr
 
G_M000_IG34:                ;; offset=0x047C
            ldr     x1, [x19, #0x20]
            lsr     x1, x1, x23
            cmp     w23, #64
            bhs     G_M000_IG36
            cbz     x1, G_M000_IG36
            rbit    x1, x1
            clz     x1, x1
            add     w1, w22, w1
            ldr     x0, [x19]
            ldrb    w0, [x0, w1, SXTW #2]
            cmp     w0, #34
            bne     G_M000_IG36
            ldr     w0, [x19, #0x08]
            sub     w2, w0, #2
            cmp     w1, w2
            bge     G_M000_IG36
            add     w2, w1, #1
            ldrb    w2, [x21, w2, SXTW #2]
            cmp     w2, #58
            bne     G_M000_IG36
            add     w2, w1, #2
            ldrb    w3, [x21, w2, SXTW #2]
            cmp     w3, #32
            bne     G_M000_IG35
            add     w2, w2, #1
 
G_M000_IG35:                ;; offset=0x04E0
            cmp     w2, w0
            bhs     G_M000_IG36
            ldrb    w0, [x21, w2, SXTW #2]
            cmp     w0, #32
            ble     G_M000_IG36
            sub     w23, w1, w22
            sxtw    x1, w22
            add     x21, x21, x1
            str     w2, [x19, #0x18]
            str     wzr, [fp, #0x68]
            b       G_M000_IG62
            align   [0 bytes for IG40]
            align   [0 bytes]
            align   [0 bytes]
            align   [0 bytes]
 
G_M000_IG36:                ;; offset=0x050C
            add     x1, fp, #104
            mov     x0, x19
            movz    x2, #0x5B48
            movk    x2, #0xC93 LSL #16
            movk    x2, #1 LSL #32
            ldr     x2, [x2]
            blr     x2
            mov     x21, x0
            mov     w23, w1
            ldr     w0, [x19, #0x18]
            sxtw    w1, w0
            ldr     w2, [x19, #0x08]
            sub     w3, w2, #2
            cmp     w1, w3
            bge     G_M000_IG38
            cmp     w1, w2
            bhs     G_M000_IG93
            ldr     x3, [x19]
            ldrb    w4, [x3, w1, UXTW #2]
            cmp     w4, #58
            bne     G_M000_IG38
            add     w22, w1, #1
            ldrb    w4, [x3, w22, UXTW #2]
            cmp     w4, #32
            bne     G_M000_IG37
            add     w24, w1, #2
            ldrb    w3, [x3, w24, UXTW #2]
            cmp     w3, #32
            bgt     G_M000_IG61
 
G_M000_IG37:                ;; offset=0x0580
            cmp     w4, #32
            bgt     G_M000_IG60
 
G_M000_IG38:                ;; offset=0x0588
            cmp     w0, w2
            bhs     G_M000_IG48
            cmp     w0, w2
            bhs     G_M000_IG93
            ldr     x3, [x19]
            ldrb    w1, [x3, w0, UXTW #2]
            cmp     w1, #32
            bgt     G_M000_IG48
 
G_M000_IG39:                ;; offset=0x05A8
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bge     G_M000_IG47
            b       G_M000_IG45
 
G_M000_IG40:                ;; offset=0x05B8
            sub     w1, w2, #8
            cmp     w0, w1
            ble     G_M000_IG42
 
G_M000_IG41:                ;; offset=0x05C4
            add     w0, w0, #1
            b       G_M000_IG44
 
G_M000_IG42:                ;; offset=0x05CC
            ldp     x1, x4, [x19]
            stp     x1, x4, [fp, #0x48]
 
G_M000_IG43:                ;; offset=0x05D4
            ldr     w1, [fp, #0x50]
            sub     w1, w1, w0
            mov     w4, w0
            add     x4, x4, w1, UXTW
            ldr     w5, [fp, #0x50]
            cmp     x4, x5
            bhi     G_M000_IG91
            ldr     x4, [fp, #0x48]
            mov     w5, w0
            add     x4, x4, x5
            cmp     w1, #8
            blt     G_M000_IG92
            ldr     x1, [x4]
            eor     x1, x1, #0x2020202020202020
            rbit    x1, x1
            clz     x1, x1
            add     w0, w0, w1,  ASR #3
 
G_M000_IG44:                ;; offset=0x0618
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bge     G_M000_IG47
 
G_M000_IG45:                ;; offset=0x0624
            cmp     w0, w2
            bhs     G_M000_IG93
            ldrb    w1, [x3, w0, UXTW #2]
            cmp     w1, #32
            beq     G_M000_IG40
 
G_M000_IG46:                ;; offset=0x0638
            sub     w4, w1, #9
            cmp     w4, #1
            ccmp    w1, #13, z, hi
            beq     G_M000_IG41
 
G_M000_IG47:                ;; offset=0x0648
            str     w0, [x19, #0x18]
 
G_M000_IG48:                ;; offset=0x064C
            ldr     w0, [x19, #0x18]
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bhs     G_M000_IG49
            sxtw    w1, w0
            ldr     x2, [x19]
            ldrb    w1, [x2, w1, UXTW #2]
            cmp     w1, #58
            bne     G_M000_IG49
            add     w0, w0, #1
            str     w0, [x19, #0x18]
            b       G_M000_IG50
            align   [0 bytes for IG52]
            align   [0 bytes]
            align   [0 bytes]
            align   [0 bytes]
 
G_M000_IG49:                ;; offset=0x067C
            mov     x0, x19
            movz    x1, #0x59C8
            movk    x1, #0xC93 LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
 
G_M000_IG50:                ;; offset=0x0694
            ldr     w0, [x19, #0x18]
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bhs     G_M000_IG62
            ldr     x2, [x19]
            ldrb    w3, [x2, w0, UXTW #2]
            cmp     w3, #32
            bgt     G_M000_IG62
 
G_M000_IG51:                ;; offset=0x06B4
            ldr     w3, [x19, #0x08]
            cmp     w0, w3
            bge     G_M000_IG59
            b       G_M000_IG57
 
G_M000_IG52:                ;; offset=0x06C4
            sub     w3, w1, #8
            cmp     w0, w3
            ble     G_M000_IG54
 
G_M000_IG53:                ;; offset=0x06D0
            add     w0, w0, #1
            b       G_M000_IG56
 
G_M000_IG54:                ;; offset=0x06D8
            ldp     x3, x4, [x19]
            stp     x3, x4, [fp, #0x38]
 
G_M000_IG55:                ;; offset=0x06E0
            ldr     w3, [fp, #0x40]
            sub     w3, w3, w0
            mov     w4, w0
            add     x4, x4, w3, UXTW
            ldr     w5, [fp, #0x40]
            cmp     x4, x5
            bhi     G_M000_IG91
            ldr     x4, [fp, #0x38]
            mov     w5, w0
            add     x4, x4, x5
            cmp     w3, #8
            blt     G_M000_IG92
            ldr     x3, [x4]
            eor     x3, x3, #0x2020202020202020
            rbit    x3, x3
            clz     x3, x3
            add     w0, w0, w3,  ASR #3
 
G_M000_IG56:                ;; offset=0x0724
            ldr     w3, [x19, #0x08]
            cmp     w0, w3
            bge     G_M000_IG59
 
G_M000_IG57:                ;; offset=0x0730
            cmp     w0, w1
            bhs     G_M000_IG93
            ldrb    w3, [x2, w0, UXTW #2]
            cmp     w3, #32
            beq     G_M000_IG52
 
G_M000_IG58:                ;; offset=0x0744
            sub     w4, w3, #9
            cmp     w4, #1
            ccmp    w3, #13, z, hi
            beq     G_M000_IG53
 
G_M000_IG59:                ;; offset=0x0754
            str     w0, [x19, #0x18]
            b       G_M000_IG62
 
G_M000_IG60:                ;; offset=0x075C
            str     w22, [x19, #0x18]
            b       G_M000_IG62
 
G_M000_IG61:                ;; offset=0x0764
            str     w24, [x19, #0x18]
 
G_M000_IG62:                ;; offset=0x0768
            ldrb    w0, [fp, #0x68]
            cbz     w0, G_M000_IG64
 
G_M000_IG63:                ;; offset=0x0770
            mov     x0, x21
            mov     w1, w23
            movz    x2, #0x8460
            movk    x2, #0x922 LSL #16
            movk    x2, #1 LSL #32
            mov     w3, #11
            movz    x4, #0x5B78
            movk    x4, #0xC93 LSL #16
            movk    x4, #1 LSL #32
            ldr     x4, [x4]
            blr     x4
            b       G_M000_IG66
 
G_M000_IG64:                ;; offset=0x07A0
            cmp     w23, #11
            bne     G_M000_IG68
 
G_M000_IG65:                ;; offset=0x07A8
            movz    x0, #0x8460
            movk    x0, #0x922 LSL #16
            movk    x0, #1 LSL #32
            ldr     x1, [x21]
            ldr     x2, [x21, #0x03]
            ldr     x3, [x0]
            ldr     x0, [x0, #0x03]
            cmp     x1, x3
            ccmp    x2, x0, 0, eq
            cset    x0, eq
 
G_M000_IG66:                ;; offset=0x07D0
            cbz     w0, G_M000_IG69
 
G_M000_IG67:                ;; offset=0x07D4
            mov     x0, x19
            movz    x1, #0x5B30
            movk    x1, #0xC93 LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
            cbnz    w0, G_M000_IG70
            mov     x0, x19
            movz    x1, #0x5F80
            movk    x1, #0xC93 LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
            mov     x15, x0
            b       G_M000_IG71
 
G_M000_IG68:                ;; offset=0x0810
            mov     w0, wzr
            b       G_M000_IG66
            align   [0 bytes for IG75]
            align   [0 bytes]
            align   [0 bytes]
            align   [0 bytes]
 
G_M000_IG69:                ;; offset=0x0818
            mov     x0, x19
            movz    x1, #0x5BA8
            movk    x1, #0xC93 LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
            b       G_M000_IG72
 
G_M000_IG70:                ;; offset=0x0834
            mov     x15, xzr
 
G_M000_IG71:                ;; offset=0x0838
            add     x14, x20, #8
            bl      CORINFO_HELP_ASSIGN_REF
 
G_M000_IG72:                ;; offset=0x0840
            ldr     w0, [x19, #0x18]
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bhs     G_M000_IG83
 
G_M000_IG73:                ;; offset=0x0850
            cmp     w0, w1
            bhs     G_M000_IG93
            ldr     x2, [x19]
            ldrb    w3, [x2, w0, UXTW #2]
            cmp     w3, #32
            bgt     G_M000_IG83
 
G_M000_IG74:                ;; offset=0x0868
            ldr     w3, [x19, #0x08]
            cmp     w0, w3
            bge     G_M000_IG82
            b       G_M000_IG80
 
G_M000_IG75:                ;; offset=0x0878
            sub     w3, w1, #8
            cmp     w0, w3
            ble     G_M000_IG77
 
G_M000_IG76:                ;; offset=0x0884
            add     w0, w0, #1
            b       G_M000_IG79
 
G_M000_IG77:                ;; offset=0x088C
            ldp     x3, x4, [x19]
            stp     x3, x4, [fp, #0x28]
 
G_M000_IG78:                ;; offset=0x0894
            ldr     w3, [fp, #0x30]
            sub     w3, w3, w0
            mov     w4, w0
            add     x4, x4, w3, UXTW
            ldr     w5, [fp, #0x30]
            cmp     x4, x5
            bhi     G_M000_IG91
            ldr     x4, [fp, #0x28]
            mov     w5, w0
            add     x4, x4, x5
            cmp     w3, #8
            blt     G_M000_IG92
            ldr     x3, [x4]
            eor     x3, x3, #0x2020202020202020
            rbit    x3, x3
            clz     x3, x3
            add     w0, w0, w3,  ASR #3
 
G_M000_IG79:                ;; offset=0x08D8
            ldr     w3, [x19, #0x08]
            cmp     w0, w3
            bge     G_M000_IG82
 
G_M000_IG80:                ;; offset=0x08E4
            cmp     w0, w1
            bhs     G_M000_IG93
            ldrb    w3, [x2, w0, UXTW #2]
            cmp     w3, #32
            beq     G_M000_IG75
 
G_M000_IG81:                ;; offset=0x08F8
            sub     w4, w3, #9
            cmp     w4, #1
            ccmp    w3, #13, z, hi
            beq     G_M000_IG76
 
G_M000_IG82:                ;; offset=0x0908
            str     w0, [x19, #0x18]
 
G_M000_IG83:                ;; offset=0x090C
            ldr     w0, [x19, #0x18]
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            blo     G_M000_IG85
 
G_M000_IG84:                ;; offset=0x091C
            mov     x0, x19
            movz    x1, #0x59C8
            movk    x1, #0xC93 LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
 
G_M000_IG85:                ;; offset=0x0934
            ldr     w0, [x19, #0x18]
            add     w1, w0, #1
            str     w1, [x19, #0x18]
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bhs     G_M000_IG93
            ldr     x1, [x19]
            ldrb    w0, [x1, w0, UXTW #2]
            cmp     w0, #44
            bne     G_M000_IG88
            stp     xzr, xzr, [fp, #0x18]
            ldr     w0, [x19, #0x18]
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bhs     G_M000_IG31
 
G_M000_IG86:                ;; offset=0x0970
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bhs     G_M000_IG93
            ldr     x1, [x19]
            ldrb    w1, [x1, w0, UXTW #2]
            cmp     w1, #32
            bgt     G_M000_IG31
 
G_M000_IG87:                ;; offset=0x098C
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bge     G_M000_IG30
            b       G_M000_IG28
 
G_M000_IG88:                ;; offset=0x099C
            cmp     w0, #125
            beq     G_M000_IG89
            mov     x0, x19
            movz    x1, #0x59C8
            movk    x1, #0xC93 LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
 
G_M000_IG89:                ;; offset=0x09BC
            ldr     w0, [x19, #0x14]
            sub     w0, w0, #1
            str     w0, [x19, #0x14]
            b       G_M000_IG18
 
G_M000_IG90:                ;; offset=0x09CC
            movz    x0, #0x4CC0
            movk    x0, #0xC94 LSL #16
            movk    x0, #1 LSL #32
            bl      CORINFO_HELP_NEWSFAST
            mov     x19, x0
            mov     w0, #115
            movz    x1, #0x8048
            movk    x1, #0xC12 LSL #16
            movk    x1, #1 LSL #32
            movz    x2, #0xC978
            movk    x2, #0xBC9 LSL #16
            movk    x2, #1 LSL #32
            ldr     x2, [x2]
            blr     x2
            mov     x1, x0
            mov     x0, x19
            movz    x2, #0x5998
            movk    x2, #0xC93 LSL #16
            movk    x2, #1 LSL #32
            ldr     x2, [x2]
            blr     x2
            mov     x0, x19
            bl      CORINFO_HELP_THROW
            brk     #0
 
G_M000_IG91:                ;; offset=0x0A2C
            movz    x0, #0xC450
            movk    x0, #0xBC9 LSL #16
            movk    x0, #1 LSL #32
            ldr     x0, [x0]
            blr     x0
            brk     #0
 
G_M000_IG92:                ;; offset=0x0A44
            mov     w0, #40
            movz    x1, #0xEC28
            movk    x1, #0xC16 LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
            brk     #0
 
G_M000_IG93:                ;; offset=0x0A60
            bl      CORINFO_HELP_RNGCHKFAIL
            brk     #0
 
RWD00  	dq	8040201008040201h, 8040201008040201h

; Total bytes of code 2664
