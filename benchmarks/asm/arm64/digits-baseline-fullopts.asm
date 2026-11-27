; Assembly listing for method IsraelLot.SimdJson.ProjectionReader:TrySkipNumericArrays(System.ReadOnlySpan`1[byte],int,int,byref):bool (FullOpts)
; Emitting BLENDED_CODE for generic ARM64 on Apple
; FullOpts code
; optimized code
; fp based frame
; fully interruptible
; No PGO data
; 0 inlinees with PGO data; 9 single block inlinees; 10 inlinees without PGO data

G_M000_IG01:                ;; offset=0x0000
            stp     fp, lr, [sp, #-0x50]!
            str     x19, [sp, #0x48]
            mov     fp, sp
            add     x9, fp, #24
            movi    v16.16b, #0
            stp     q16, q16, [x9]
            stp     xzr, xzr, [x9, #0x20]
 
G_M000_IG02:                ;; offset=0x001C
            mov     w5, #1
            add     w19, w2, #1
            b       G_M000_IG04
            align   [0 bytes for IG06]
            align   [0 bytes]
            align   [0 bytes]
            align   [0 bytes]
 
G_M000_IG03:                ;; offset=0x0028
            add     w19, w19, #1
 
G_M000_IG04:                ;; offset=0x002C
            cmp     w19, w1
            bge     G_M000_IG14
 
G_M000_IG05:                ;; offset=0x0034
            cmp     w19, w1
            bhs     G_M000_IG45
            ldrb    w2, [x0, w19, UXTW #2]
            cmp     w2, #91
            bne     G_M000_IG07
 
G_M000_IG06:                ;; offset=0x0048
            add     w5, w5, #1
            cmp     w5, w3
            bgt     G_M000_IG14
            add     w19, w19, #1
            cmp     w19, w1
            beq     G_M000_IG14
            cmp     w19, w1
            bhs     G_M000_IG45
            ldrb    w2, [x0, w19, UXTW #2]
            cmp     w2, #93
            beq     G_M000_IG11
            cmp     w2, #91
            beq     G_M000_IG06
 
G_M000_IG07:                ;; offset=0x007C
            mov     x2, x0
            sxtw    w6, w1
            sxtw    w7, w19
            cmp     w7, w6
            bge     G_M000_IG08
            ldrb    w8, [x2, w7, UXTW #2]
            cmp     w8, #45
            bne     G_M000_IG08
            add     w7, w19, #1
 
G_M000_IG08:                ;; offset=0x00A0
            cmp     w7, w6
            bge     G_M000_IG09
            ldrb    w8, [x2, w7, UXTW #2]
            sub     w9, w8, #48
            cmp     w9, #9
            bhi     G_M000_IG09
            add     w7, w7, #1
            cmp     w8, #48
            bne     G_M000_IG19
            cmp     w7, w6
            bge     G_M000_IG26
            cmp     w7, w6
            bhs     G_M000_IG45
            ldrb    w2, [x2, w7, UXTW #2]
            sub     w6, w2, #48
            cmp     w6, #9
            bhi     G_M000_IG26
 
G_M000_IG09:                ;; offset=0x00E4
            mvn     w2, w7
 
G_M000_IG10:                ;; offset=0x00E8
            sxtw    w19, w2
            tbnz    w19, #31, G_M000_IG18
 
G_M000_IG11:                ;; offset=0x00F0
            cmp     w19, w1
            bge     G_M000_IG13
            align   [0 bytes for IG12]
            align   [0 bytes]
            align   [0 bytes]
            align   [0 bytes]
 
G_M000_IG12:                ;; offset=0x00F8
            cmp     w19, w1
            bhs     G_M000_IG45
            ldrb    w2, [x0, w19, UXTW #2]
            cmp     w2, #93
            bne     G_M000_IG13
            add     w19, w19, #1
            sub     w5, w5, #1
            cbz     w5, G_M000_IG16
            cmp     w19, w1
            blt     G_M000_IG12
 
G_M000_IG13:                ;; offset=0x0120
            cmp     w19, w1
            bge     G_M000_IG14
            cmp     w19, w1
            bhs     G_M000_IG45
            ldrb    w2, [x0, w19, UXTW #2]
            cmp     w2, #44
            beq     G_M000_IG03
 
G_M000_IG14:                ;; offset=0x013C
            str     w19, [x4]
            mov     w0, wzr
 
G_M000_IG15:                ;; offset=0x0144
            ldr     x19, [sp, #0x48]
            ldp     fp, lr, [sp], #0x50
            ret     lr
 
G_M000_IG16:                ;; offset=0x0150
            str     w19, [x4]
            mov     w0, #1
 
G_M000_IG17:                ;; offset=0x0158
            ldr     x19, [sp, #0x48]
            ldp     fp, lr, [sp], #0x50
            ret     lr
 
G_M000_IG18:                ;; offset=0x0164
            mvn     w19, w2
            b       G_M000_IG14
            align   [0 bytes for IG20]
            align   [0 bytes]
            align   [0 bytes]
            align   [0 bytes]
 
G_M000_IG19:                ;; offset=0x016C
            str     x2, [fp, #0x38]
            str     w6, [fp, #0x40]
            ldr     w2, [fp, #0x40]
            sub     w2, w2, #8
            cmp     w7, w2
            bgt     G_M000_IG21
 
G_M000_IG20:                ;; offset=0x0184
            ldr     w6, [fp, #0x40]
            sub     w6, w6, w7
            mov     w8, w7
            add     x8, x8, w6, UXTW
            ldr     w9, [fp, #0x40]
            cmp     x8, x9
            bhi     G_M000_IG43
            ldr     x8, [fp, #0x38]
            mov     w9, w7
            add     x8, x8, x9
            cmp     w6, #8
            blt     G_M000_IG44
            ldr     x6, [x8]
            movz    x8, #0x4646
            movk    x8, #0x4646 LSL #16
            movk    x8, #0x4646 LSL #32
            movk    x8, #0x4646 LSL #48
            add     x8, x6, x8
            movz    x9, #0xCFD0
            movk    x9, #0xCFCF LSL #16
            movk    x9, #0xCFCF LSL #32
            movk    x9, #0xCFCF LSL #48
            add     x6, x6, x9
            orr     x6, x8, x6
            and     x6, x6, #0x8080808080808080
            cbnz    x6, G_M000_IG25
            add     w7, w7, #8
            cmp     w7, w2
            ble     G_M000_IG20
 
G_M000_IG21:                ;; offset=0x01F8
            ldr     w6, [fp, #0x40]
            cmp     w7, w6
            bge     G_M000_IG23
            tbnz    w7, #31, G_M000_IG24
            align   [0 bytes for IG22]
            align   [0 bytes]
            align   [0 bytes]
            align   [0 bytes]
 
G_M000_IG22:                ;; offset=0x0208
            ldr     x2, [fp, #0x38]
            ldrb    w2, [x2, w7, UXTW #2]
            sub     w2, w2, #48
            cmp     w2, #9
            bhi     G_M000_IG23
            add     w7, w7, #1
            ldr     w2, [fp, #0x40]
            cmp     w7, w2
            blt     G_M000_IG22
 
G_M000_IG23:                ;; offset=0x022C
            b       G_M000_IG26
            align   [0 bytes for IG27]
            align   [0 bytes]
            align   [0 bytes]
            align   [0 bytes]
 
G_M000_IG24:                ;; offset=0x0230
            ldr     w2, [fp, #0x40]
            cmp     w7, w2
            bhs     G_M000_IG45
            ldr     x2, [fp, #0x38]
            ldrb    w2, [x2, w7, UXTW #2]
            sub     w2, w2, #48
            cmp     w2, #9
            bhi     G_M000_IG23
            add     w7, w7, #1
            ldr     w2, [fp, #0x40]
            cmp     w7, w2
            bge     G_M000_IG23
            b       G_M000_IG24
 
G_M000_IG25:                ;; offset=0x0264
            rbit    x2, x6
            clz     x2, x2
            add     w7, w7, w2,  ASR #3
 
G_M000_IG26:                ;; offset=0x0270
            cmp     w7, w1
            bge     G_M000_IG33
            cmp     w7, w1
            bhs     G_M000_IG45
            ldrb    w2, [x0, w7, UXTW #2]
            cmp     w2, #46
            bne     G_M000_IG33
            add     w7, w7, #1
            cmp     w7, w1
            beq     G_M000_IG09
            cmp     w7, w1
            bhs     G_M000_IG45
            ldrb    w2, [x0, w7, UXTW #2]
            sub     w2, w2, #48
            cmp     w2, #9
            bhi     G_M000_IG09
            str     x0, [fp, #0x28]
            str     w1, [fp, #0x30]
            add     w7, w7, #1
            ldr     w2, [fp, #0x30]
            sub     w2, w2, #8
            cmp     w7, w2
            bgt     G_M000_IG28
 
G_M000_IG27:                ;; offset=0x02CC
            ldr     w6, [fp, #0x30]
            sub     w6, w6, w7
            mov     w8, w7
            add     x8, x8, w6, UXTW
            ldr     w9, [fp, #0x30]
            cmp     x8, x9
            bhi     G_M000_IG43
            ldr     x8, [fp, #0x28]
            mov     w9, w7
            add     x8, x8, x9
            cmp     w6, #8
            blt     G_M000_IG44
            ldr     x6, [x8]
            movz    x8, #0x4646
            movk    x8, #0x4646 LSL #16
            movk    x8, #0x4646 LSL #32
            movk    x8, #0x4646 LSL #48
            add     x8, x6, x8
            movz    x9, #0xCFD0
            movk    x9, #0xCFCF LSL #16
            movk    x9, #0xCFCF LSL #32
            movk    x9, #0xCFCF LSL #48
            add     x6, x6, x9
            orr     x6, x8, x6
            and     x6, x6, #0x8080808080808080
            cbnz    x6, G_M000_IG32
            add     w7, w7, #8
            cmp     w7, w2
            ble     G_M000_IG27
 
G_M000_IG28:                ;; offset=0x0340
            ldr     w6, [fp, #0x30]
            cmp     w7, w6
            bge     G_M000_IG30
            tbnz    w7, #31, G_M000_IG31
            align   [0 bytes for IG29]
            align   [0 bytes]
            align   [0 bytes]
            align   [0 bytes]
 
G_M000_IG29:                ;; offset=0x0350
            ldr     x2, [fp, #0x28]
            ldrb    w2, [x2, w7, UXTW #2]
            sub     w2, w2, #48
            cmp     w2, #9
            bhi     G_M000_IG30
            add     w7, w7, #1
            ldr     w2, [fp, #0x30]
            cmp     w7, w2
            blt     G_M000_IG29
 
G_M000_IG30:                ;; offset=0x0374
            b       G_M000_IG33
            align   [0 bytes for IG37]
            align   [0 bytes]
            align   [0 bytes]
            align   [0 bytes]
 
G_M000_IG31:                ;; offset=0x0378
            ldr     w2, [fp, #0x30]
            cmp     w7, w2
            bhs     G_M000_IG45
            ldr     x2, [fp, #0x28]
            ldrb    w2, [x2, w7, UXTW #2]
            sub     w2, w2, #48
            cmp     w2, #9
            bhi     G_M000_IG30
            add     w7, w7, #1
            ldr     w2, [fp, #0x30]
            cmp     w7, w2
            bge     G_M000_IG30
            b       G_M000_IG31
 
G_M000_IG32:                ;; offset=0x03AC
            rbit    x2, x6
            clz     x2, x2
            add     w7, w7, w2,  ASR #3
 
G_M000_IG33:                ;; offset=0x03B8
            cmp     w7, w1
            bge     G_M000_IG42
            cmp     w7, w1
            bhs     G_M000_IG45
            ldrb    w2, [x0, w7, UXTW #2]
            orr     w2, w2, #32
            cmp     w2, #101
            bne     G_M000_IG42
            add     w7, w7, #1
            cmp     w7, w1
            cset    x2, lt
            cbz     w2, G_M000_IG35
            cmp     w7, w1
            bhs     G_M000_IG45
            ldrb    w2, [x0, w7, UXTW #2]
            mov     w6, #45
            cmp     w2, #43
            ccmp    w2, w6, z, ne
            beq     G_M000_IG34
            mov     w2, wzr
            b       G_M000_IG35
 
G_M000_IG34:                ;; offset=0x040C
            mov     w2, #1
 
G_M000_IG35:                ;; offset=0x0410
            cbz     w2, G_M000_IG36
            add     w7, w7, #1
 
G_M000_IG36:                ;; offset=0x0418
            cmp     w7, w1
            beq     G_M000_IG09
            cmp     w7, w1
            bhs     G_M000_IG45
            ldrb    w2, [x0, w7, UXTW #2]
            sub     w2, w2, #48
            cmp     w2, #9
            bhi     G_M000_IG09
            str     x0, [fp, #0x18]
            str     w1, [fp, #0x20]
            add     w7, w7, #1
            ldr     w2, [fp, #0x20]
            sub     w2, w2, #8
            cmp     w7, w2
            bgt     G_M000_IG38
 
G_M000_IG37:                ;; offset=0x0454
            ldr     w6, [fp, #0x20]
            sub     w8, w6, w7
            mov     w9, w7
            add     x9, x9, w8, UXTW
            cmp     x9, w6, UXTW
            bhi     G_M000_IG43
            ldr     x6, [fp, #0x18]
            mov     w9, w7
            add     x6, x6, x9
            cmp     w8, #8
            blt     G_M000_IG44
            ldr     x6, [x6]
            movz    x8, #0x4646
            movk    x8, #0x4646 LSL #16
            movk    x8, #0x4646 LSL #32
            movk    x8, #0x4646 LSL #48
            add     x8, x6, x8
            movz    x9, #0xCFD0
            movk    x9, #0xCFCF LSL #16
            movk    x9, #0xCFCF LSL #32
            movk    x9, #0xCFCF LSL #48
            add     x6, x6, x9
            orr     x6, x8, x6
            and     x6, x6, #0x8080808080808080
            cbnz    x6, G_M000_IG41
            add     w7, w7, #8
            cmp     w7, w2
            ble     G_M000_IG37
 
G_M000_IG38:                ;; offset=0x04C4
            ldr     w6, [fp, #0x20]
            cmp     w7, w6
            bge     G_M000_IG40
            align   [0 bytes for IG39]
            align   [0 bytes]
            align   [0 bytes]
            align   [0 bytes]
 
G_M000_IG39:                ;; offset=0x04D0
            ldr     w2, [fp, #0x20]
            cmp     w7, w2
            bhs     G_M000_IG45
            ldr     x2, [fp, #0x18]
            ldrb    w2, [x2, w7, UXTW #2]
            sub     w2, w2, #48
            cmp     w2, #9
            bhi     G_M000_IG40
            add     w7, w7, #1
            ldr     w2, [fp, #0x20]
            cmp     w7, w2
            blt     G_M000_IG39
 
G_M000_IG40:                ;; offset=0x0500
            b       G_M000_IG42
 
G_M000_IG41:                ;; offset=0x0504
            rbit    x2, x6
            clz     x2, x2
            add     w7, w7, w2,  ASR #3
 
G_M000_IG42:                ;; offset=0x0510
            sxtw    w2, w7
            b       G_M000_IG10
 
G_M000_IG43:                ;; offset=0x0518
            movz    x0, #0xD950
            movk    x0, #0x8D1 LSL #16
            movk    x0, #1 LSL #32
            ldr     x0, [x0]
            blr     x0
            brk     #0
 
G_M000_IG44:                ;; offset=0x0530
            mov     w0, #40
            movz    x1, #0x58A8
            movk    x1, #0x8D1 LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
            brk     #0
 
G_M000_IG45:                ;; offset=0x054C
            bl      CORINFO_HELP_RNGCHKFAIL
            brk     #0
 
; Total bytes of code 1364
