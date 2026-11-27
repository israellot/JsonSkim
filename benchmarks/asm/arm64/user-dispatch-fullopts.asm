; Assembly listing for method PocoFastContext:__SimdJsonRead9(byref):ProjectionBenchmarks.Models.TwitterUser (FullOpts)
; Emitting BLENDED_CODE for generic ARM64 on Apple
; FullOpts code
; optimized code
; fp based frame
; partially interruptible
; No PGO data
; 3 inlinees with PGO data; 18 single block inlinees; 17 inlinees without PGO data

G_M000_IG01:                ;; offset=0x0000
            stp     fp, lr, [sp, #-0x90]!
            stp     d8, d9, [sp, #0x20]
            stp     d10, d11, [sp, #0x30]
            stp     d12, d13, [sp, #0x40]
            stp     d14, d15, [sp, #0x50]
            stp     x19, x20, [sp, #0x60]
            stp     x21, x22, [sp, #0x70]
            stp     x23, x24, [sp, #0x80]
            mov     fp, sp
            str     xzr, [fp, #0x18]
            mov     x19, x0
 
G_M000_IG02:                ;; offset=0x002C
            mov     x0, x19
            movz    x1, #0x5B78
            movk    x1, #0xB0D LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
            cbnz    w0, G_M000_IG11
 
G_M000_IG03:                ;; offset=0x0048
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
 
G_M000_IG04:                ;; offset=0x0078
            mov     x0, x19
            movz    x1, #0x59F8
            movk    x1, #0xB0D LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
            b       G_M000_IG06
 
G_M000_IG05:                ;; offset=0x0094
            add     w0, w20, #1
            str     w0, [x19, #0x18]
 
G_M000_IG06:                ;; offset=0x009C
            ldr     w0, [x19, #0x14]
            cmp     w0, #64
            blt     G_M000_IG07
            bl      System.Runtime.CompilerServices.RuntimeHelpers:TryEnsureSufficientExecutionStack():bool
            cbz     w0, G_M000_IG45
 
G_M000_IG07:                ;; offset=0x00B0
            ldr     w0, [x19, #0x14]
            add     w0, w0, #1
            str     w0, [x19, #0x14]
            movz    x0, #0xC6F0
            movk    x0, #0xAD8 LSL #16
            movk    x0, #1 LSL #32
            bl      CORINFO_HELP_NEWSFAST
            mov     x20, x0
            ldr     w1, [x19, #0x18]
            ldr     w0, [x19, #0x08]
            cmp     w1, w0
            bhs     G_M000_IG08
            ldr     x0, [x19]
            ldrb    w0, [x0, w1, UXTW #2]
            cmp     w0, #32
            bgt     G_M000_IG08
            mov     x0, x19
            movz    x2, #0x59C8
            movk    x2, #0xB0D LSL #16
            movk    x2, #1 LSL #32
            ldr     x2, [x2]
            blr     x2
 
G_M000_IG08:                ;; offset=0x0108
            ldr     w21, [x19, #0x18]
            ldr     w0, [x19, #0x08]
            cmp     w21, w0
            bhs     G_M000_IG38
            sxtw    w0, w21
            ldr     x1, [x19]
            ldrb    w0, [x1, w0, UXTW #2]
            cmp     w0, #125
            bne     G_M000_IG38
            add     w0, w21, #1
            str     w0, [x19, #0x18]
            ldr     w0, [x19, #0x14]
            sub     w0, w0, #1
            str     w0, [x19, #0x14]
 
G_M000_IG09:                ;; offset=0x0140
            mov     x0, x20
 
G_M000_IG10:                ;; offset=0x0144
            ldp     x23, x24, [sp, #0x80]
            ldp     x21, x22, [sp, #0x70]
            ldp     x19, x20, [sp, #0x60]
            ldp     d14, d15, [sp, #0x50]
            ldp     d12, d13, [sp, #0x40]
            ldp     d10, d11, [sp, #0x30]
            ldp     d8, d9, [sp, #0x20]
            ldp     fp, lr, [sp], #0x90
            ret     lr
 
G_M000_IG11:                ;; offset=0x0168
            mov     x0, xzr
 
G_M000_IG12:                ;; offset=0x016C
            ldp     x23, x24, [sp, #0x80]
            ldp     x21, x22, [sp, #0x70]
            ldp     x19, x20, [sp, #0x60]
            ldp     d14, d15, [sp, #0x50]
            ldp     d12, d13, [sp, #0x40]
            ldp     d10, d11, [sp, #0x30]
            ldp     d8, d9, [sp, #0x20]
            ldp     fp, lr, [sp], #0x90
            ret     lr
 
G_M000_IG13:                ;; offset=0x0190
            add     x1, fp, #24
            mov     x0, x19
            movz    x2, #0x5B90
            movk    x2, #0xB0D LSL #16
            movk    x2, #1 LSL #32
            ldr     x2, [x2]
            blr     x2
            mov     x21, x0
            mov     w23, w1
            ldr     w1, [x19, #0x18]
            sxtw    w0, w1
            ldr     w2, [x19, #0x08]
            sub     w3, w2, #2
            cmp     w0, w3
            bge     G_M000_IG15
            cmp     w0, w2
            bhs     G_M000_IG46
            ldr     x3, [x19]
            ldrb    w4, [x3, w0, UXTW #2]
            cmp     w4, #58
            bne     G_M000_IG15
            add     w22, w0, #1
            ldrb    w4, [x3, w22, UXTW #2]
            cmp     w4, #32
            bne     G_M000_IG14
            add     w24, w0, #2
            ldrb    w3, [x3, w24, UXTW #2]
            cmp     w3, #32
            bgt     G_M000_IG20
 
G_M000_IG14:                ;; offset=0x0204
            cmp     w4, #32
            bgt     G_M000_IG19
 
G_M000_IG15:                ;; offset=0x020C
            cmp     w1, w2
            bhs     G_M000_IG16
            cmp     w1, w2
            bhs     G_M000_IG46
            ldr     x3, [x19]
            ldrb    w0, [x3, w1, UXTW #2]
            cmp     w0, #32
            bgt     G_M000_IG16
            mov     x0, x19
            movz    x2, #0x59C8
            movk    x2, #0xB0D LSL #16
            movk    x2, #1 LSL #32
            ldr     x2, [x2]
            blr     x2
 
G_M000_IG16:                ;; offset=0x0244
            ldr     w0, [x19, #0x18]
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bhs     G_M000_IG17
            sxtw    w1, w0
            ldr     x2, [x19]
            ldrb    w1, [x2, w1, UXTW #2]
            cmp     w1, #58
            bne     G_M000_IG17
            add     w0, w0, #1
            str     w0, [x19, #0x18]
            b       G_M000_IG18
 
G_M000_IG17:                ;; offset=0x0274
            mov     x0, x19
            movz    x1, #0x59F8
            movk    x1, #0xB0D LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
 
G_M000_IG18:                ;; offset=0x028C
            ldr     w1, [x19, #0x18]
            ldr     w0, [x19, #0x08]
            cmp     w1, w0
            bhs     G_M000_IG21
            ldr     x0, [x19]
            ldrb    w0, [x0, w1, UXTW #2]
            cmp     w0, #32
            bgt     G_M000_IG21
            mov     x0, x19
            movz    x2, #0x59C8
            movk    x2, #0xB0D LSL #16
            movk    x2, #1 LSL #32
            ldr     x2, [x2]
            blr     x2
            b       G_M000_IG21
 
G_M000_IG19:                ;; offset=0x02C8
            str     w22, [x19, #0x18]
            b       G_M000_IG21
 
G_M000_IG20:                ;; offset=0x02D0
            str     w24, [x19, #0x18]
 
G_M000_IG21:                ;; offset=0x02D4
            ldrb    w0, [fp, #0x18]
            cbz     w0, G_M000_IG23
 
G_M000_IG22:                ;; offset=0x02DC
            mov     x0, x21
            mov     w1, w23
            movz    x2, #0xC460
            movk    x2, #296 LSL #16
            movk    x2, #1 LSL #32
            mov     w3, #11
            movz    x4, #0x5BC0
            movk    x4, #0xB0D LSL #16
            movk    x4, #1 LSL #32
            ldr     x4, [x4]
            blr     x4
            b       G_M000_IG25
 
G_M000_IG23:                ;; offset=0x030C
            cmp     w23, #11
            bne     G_M000_IG27
 
G_M000_IG24:                ;; offset=0x0314
            movz    x0, #0xC460
            movk    x0, #296 LSL #16
            movk    x0, #1 LSL #32
            ldr     x1, [x21]
            ldr     x2, [x21, #0x03]
            ldr     x3, [x0]
            ldr     x0, [x0, #0x03]
            cmp     x1, x3
            ccmp    x2, x0, 0, eq
            cset    x0, eq
 
G_M000_IG25:                ;; offset=0x033C
            cbz     w0, G_M000_IG28
 
G_M000_IG26:                ;; offset=0x0340
            mov     x0, x19
            movz    x1, #0x5B78
            movk    x1, #0xB0D LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
            cbnz    w0, G_M000_IG29
            mov     x0, x19
            movz    x1, #0x5FF8
            movk    x1, #0xB0D LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
            mov     x15, x0
            b       G_M000_IG30
 
G_M000_IG27:                ;; offset=0x037C
            mov     w0, wzr
            b       G_M000_IG25
 
G_M000_IG28:                ;; offset=0x0384
            mov     x0, x19
            movz    x1, #0x5BF0
            movk    x1, #0xB0D LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
            b       G_M000_IG31
 
G_M000_IG29:                ;; offset=0x03A0
            mov     x15, xzr
 
G_M000_IG30:                ;; offset=0x03A4
            add     x14, x20, #8
            bl      CORINFO_HELP_ASSIGN_REF
 
G_M000_IG31:                ;; offset=0x03AC
            ldr     w1, [x19, #0x18]
            ldr     w0, [x19, #0x08]
            cmp     w1, w0
            bhs     G_M000_IG33
 
G_M000_IG32:                ;; offset=0x03BC
            ldr     w0, [x19, #0x08]
            cmp     w1, w0
            bhs     G_M000_IG46
            ldr     x0, [x19]
            ldrb    w0, [x0, w1, UXTW #2]
            cmp     w0, #32
            bgt     G_M000_IG33
            mov     x0, x19
            movz    x2, #0x59C8
            movk    x2, #0xB0D LSL #16
            movk    x2, #1 LSL #32
            ldr     x2, [x2]
            blr     x2
 
G_M000_IG33:                ;; offset=0x03F0
            ldr     w0, [x19, #0x18]
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            blo     G_M000_IG35
 
G_M000_IG34:                ;; offset=0x0400
            mov     x0, x19
            movz    x1, #0x59F8
            movk    x1, #0xB0D LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
 
G_M000_IG35:                ;; offset=0x0418
            ldr     w0, [x19, #0x18]
            add     w1, w0, #1
            str     w1, [x19, #0x18]
            ldr     w1, [x19, #0x08]
            cmp     w0, w1
            bhs     G_M000_IG46
            ldr     x2, [x19]
            ldrb    w21, [x2, w0, UXTW #2]
            cmp     w21, #44
            bne     G_M000_IG43
            ldr     w2, [x19, #0x18]
            cmp     w2, w1
            bhs     G_M000_IG38
 
G_M000_IG36:                ;; offset=0x044C
            cmp     w2, w1
            bhs     G_M000_IG46
            ldr     x0, [x19]
            ldrb    w0, [x0, w2, UXTW #2]
            cmp     w0, #32
            bgt     G_M000_IG38
 
G_M000_IG37:                ;; offset=0x0464
            mov     x0, x19
            mov     w1, w2
            movz    x2, #0x59C8
            movk    x2, #0xB0D LSL #16
            movk    x2, #1 LSL #32
            ldr     x2, [x2]
            blr     x2
 
G_M000_IG38:                ;; offset=0x0480
            ldr     x0, [x19]
            mov     x21, x0
            ldr     w1, [x19, #0x18]
            ldr     w2, [x19, #0x08]
            cmp     w1, w2
            bhs     G_M000_IG13
 
G_M000_IG39:                ;; offset=0x0498
            ldrb    w2, [x21, w1, SXTW #2]
            cmp     w2, #34
            bne     G_M000_IG13
            add     w22, w1, #1
            ldr     w1, [x19, #0x1C]
            sub     w1, w22, w1
            add     w23, w1, #64
            cmp     w23, #64
            blo     G_M000_IG41
            ldr     w1, [x19, #0x08]
            sub     w1, w1, #64
            cmp     w22, w1
            bgt     G_M000_IG41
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
            blt     G_M000_IG40
            ldr     x1, [x19, #0x08]
            mov     w2, w22
            mov     v0.16b, v8.16b
            mov     v1.16b, v9.16b
            mov     v2.16b, v10.16b
            mov     v3.16b, v11.16b
            movz    x3, #0x5BA8
            movk    x3, #0xB0D LSL #16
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
            cbnz    w0, G_M000_IG40
            mov     x0, x19
            movz    x1, #0x59F8
            movk    x1, #0xB0D LSL #16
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
 
G_M000_IG40:                ;; offset=0x05A0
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
 
G_M000_IG41:                ;; offset=0x0634
            ldr     x1, [x19, #0x20]
            lsr     x1, x1, x23
            cmp     w23, #64
            bhs     G_M000_IG13
            cbz     x1, G_M000_IG13
            rbit    x1, x1
            clz     x23, x1
            add     w1, w22, w23
            ldr     x0, [x19]
            ldrb    w0, [x0, w1, SXTW #2]
            cmp     w0, #34
            bne     G_M000_IG13
            ldr     w0, [x19, #0x08]
            sub     w2, w0, #2
            cmp     w1, w2
            bge     G_M000_IG13
            add     w2, w1, #1
            ldrb    w2, [x21, w2, SXTW #2]
            cmp     w2, #58
            bne     G_M000_IG13
            add     w1, w1, #2
            ldrb    w2, [x21, w1, SXTW #2]
            cmp     w2, #32
            bne     G_M000_IG42
            add     w1, w1, #1
 
G_M000_IG42:                ;; offset=0x0698
            cmp     w1, w0
            bhs     G_M000_IG13
            ldrb    w0, [x21, w1, SXTW #2]
            cmp     w0, #32
            ble     G_M000_IG13
            sxtw    x0, w22
            add     x21, x21, x0
            str     w1, [x19, #0x18]
            str     wzr, [fp, #0x18]
            b       G_M000_IG21
 
G_M000_IG43:                ;; offset=0x06C0
            cmp     w21, #125
            beq     G_M000_IG44
            mov     x0, x19
            movz    x1, #0x59F8
            movk    x1, #0xB0D LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
 
G_M000_IG44:                ;; offset=0x06E0
            ldr     w0, [x19, #0x14]
            sub     w0, w0, #1
            str     w0, [x19, #0x14]
            b       G_M000_IG09
 
G_M000_IG45:                ;; offset=0x06F0
            movz    x0, #0x4D20
            movk    x0, #0xB0E LSL #16
            movk    x0, #1 LSL #32
            bl      CORINFO_HELP_NEWSFAST
            mov     x19, x0
            mov     w0, #115
            movz    x1, #0x8048
            movk    x1, #0xA8C LSL #16
            movk    x1, #1 LSL #32
            movz    x2, #0xC978
            movk    x2, #0xA43 LSL #16
            movk    x2, #1 LSL #32
            ldr     x2, [x2]
            blr     x2
            mov     x1, x0
            mov     x0, x19
            movz    x2, #0x59B0
            movk    x2, #0xB0D LSL #16
            movk    x2, #1 LSL #32
            ldr     x2, [x2]
            blr     x2
            mov     x0, x19
            bl      CORINFO_HELP_THROW
            brk     #0
 
G_M000_IG46:                ;; offset=0x0750
            bl      CORINFO_HELP_RNGCHKFAIL
            brk     #0
 
RWD00  	dq	8040201008040201h, 8040201008040201h

; Total bytes of code 1880
