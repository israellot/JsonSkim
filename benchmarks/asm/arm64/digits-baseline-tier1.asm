; Assembly listing for method IsraelLot.SimdJson.ProjectionReader:TrySkipNumericArrays(System.ReadOnlySpan`1[byte],int,int,byref):bool (Tier1)
; Emitting BLENDED_CODE for generic ARM64 on Apple
; Tier1 code
; optimized code
; optimized using Synthesized PGO
; fp based frame
; fully interruptible
; with Synthesized PGO: fgCalledCount is 100
; 10 inlinees with PGO data; 9 single block inlinees; 0 inlinees without PGO data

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
            b       G_M000_IG20
            align   [0 bytes for IG07]
            align   [0 bytes]
            align   [0 bytes]
            align   [0 bytes]
 
G_M000_IG03:                ;; offset=0x0028
            mov     x2, x0
            sxtw    w6, w1
            sxtw    w7, w19
            cmp     w7, w6
            bge     G_M000_IG06
 
G_M000_IG04:                ;; offset=0x003C
            ldrb    w8, [x2, w7, UXTW #2]
            cmp     w8, #45
            bne     G_M000_IG06
 
G_M000_IG05:                ;; offset=0x0048
            add     w7, w19, #1
 
G_M000_IG06:                ;; offset=0x004C
            cmp     w7, w6
            bge     G_M000_IG35
            ldrb    w8, [x2, w7, UXTW #2]
            sub     w9, w8, #48
            cmp     w9, #9
            bhi     G_M000_IG35
            add     w7, w7, #1
            cmp     w8, #48
            beq     G_M000_IG40
            str     x2, [fp, #0x38]
            str     w6, [fp, #0x40]
            ldr     w6, [fp, #0x40]
            sub     w6, w6, #8
            cmp     w7, w6
            bgt     G_M000_IG36
 
G_M000_IG07:                ;; offset=0x0088
            ldr     w2, [fp, #0x40]
            sub     w2, w2, w7
            mov     w8, w7
            add     x8, x8, w2, UXTW
            ldr     w9, [fp, #0x40]
            cmp     x8, x9
            bhi     G_M000_IG56
            ldr     x8, [fp, #0x38]
            mov     w9, w7
            add     x8, x8, x9
            cmp     w2, #8
            blt     G_M000_IG57
            ldr     x2, [x8]
            movz    x8, #0x4646
            movk    x8, #0x4646 LSL #16
            movk    x8, #0x4646 LSL #32
            movk    x8, #0x4646 LSL #48
            add     x8, x2, x8
            movz    x9, #0xCFD0
            movk    x9, #0xCFCF LSL #16
            movk    x9, #0xCFCF LSL #32
            movk    x9, #0xCFCF LSL #48
            add     x2, x2, x9
            orr     x2, x8, x2
            and     x2, x2, #0x8080808080808080
            cbz     x2, G_M000_IG26
 
G_M000_IG08:                ;; offset=0x00F0
            rbit    x6, x2
            clz     x2, x6
            add     w7, w7, w2,  ASR #3
 
G_M000_IG09:                ;; offset=0x00FC
            cmp     w7, w1
            bge     G_M000_IG12
            cmp     w7, w1
            bhs     G_M000_IG58
            ldrb    w2, [x0, w7, UXTW #2]
            cmp     w2, #46
            bne     G_M000_IG12
            add     w7, w7, #1
            cmp     w7, w1
            beq     G_M000_IG35
            cmp     w7, w1
            bhs     G_M000_IG58
            ldrb    w2, [x0, w7, UXTW #2]
            sub     w2, w2, #48
            cmp     w2, #9
            bhi     G_M000_IG35
            str     x0, [fp, #0x28]
            str     w1, [fp, #0x30]
            add     w7, w7, #1
            ldr     w2, [fp, #0x30]
            sub     w6, w2, #8
            cmp     w7, w6
            bgt     G_M000_IG41
            align   [0 bytes for IG10]
            align   [0 bytes]
            align   [0 bytes]
            align   [0 bytes]
 
G_M000_IG10:                ;; offset=0x0158
            ldr     w2, [fp, #0x30]
            sub     w2, w2, w7
            mov     w8, w7
            add     x8, x8, w2, UXTW
            ldr     w9, [fp, #0x30]
            cmp     x8, x9
            bhi     G_M000_IG56
            ldr     x8, [fp, #0x28]
            mov     w9, w7
            add     x8, x8, x9
            cmp     w2, #8
            blt     G_M000_IG57
            ldr     x2, [x8]
            movz    x8, #0x4646
            movk    x8, #0x4646 LSL #16
            movk    x8, #0x4646 LSL #32
            movk    x8, #0x4646 LSL #48
            add     x8, x2, x8
            movz    x9, #0xCFD0
            movk    x9, #0xCFCF LSL #16
            movk    x9, #0xCFCF LSL #32
            movk    x9, #0xCFCF LSL #48
            add     x2, x2, x9
            orr     x2, x8, x2
            and     x2, x2, #0x8080808080808080
            cbz     x2, G_M000_IG27
 
G_M000_IG11:                ;; offset=0x01C0
            rbit    x2, x2
            clz     x2, x2
            add     w7, w7, w2,  ASR #3
 
G_M000_IG12:                ;; offset=0x01CC
            cmp     w7, w1
            bge     G_M000_IG13
            cmp     w7, w1
            bhs     G_M000_IG58
            ldrb    w2, [x0, w7, UXTW #2]
            orr     w2, w2, #32
            cmp     w2, #101
            beq     G_M000_IG45
 
G_M000_IG13:                ;; offset=0x01EC
            sxtw    w2, w7
 
G_M000_IG14:                ;; offset=0x01F0
            sxtw    w19, w2
            tbnz    w19, #31, G_M000_IG30
 
G_M000_IG15:                ;; offset=0x01F8
            cmp     w19, w1
            bge     G_M000_IG17
            align   [0 bytes for IG16]
            align   [0 bytes]
            align   [0 bytes]
            align   [0 bytes]
 
G_M000_IG16:                ;; offset=0x0200
            cmp     w19, w1
            bhs     G_M000_IG58
            ldrb    w2, [x0, w19, UXTW #2]
            cmp     w2, #93
            beq     G_M000_IG28
 
G_M000_IG17:                ;; offset=0x0214
            cmp     w19, w1
            bge     G_M000_IG31
 
G_M000_IG18:                ;; offset=0x021C
            cmp     w19, w1
            bhs     G_M000_IG58
            ldrb    w2, [x0, w19, UXTW #2]
            cmp     w2, #44
            bne     G_M000_IG31
 
G_M000_IG19:                ;; offset=0x0230
            add     w19, w19, #1
 
G_M000_IG20:                ;; offset=0x0234
            cmp     w19, w1
            bge     G_M000_IG31
 
G_M000_IG21:                ;; offset=0x023C
            cmp     w19, w1
            bhs     G_M000_IG58
            ldrb    w2, [x0, w19, UXTW #2]
            cmp     w2, #91
            bne     G_M000_IG03
            align   [0 bytes for IG22]
            align   [0 bytes]
            align   [0 bytes]
            align   [0 bytes]
 
G_M000_IG22:                ;; offset=0x0250
            add     w5, w5, #1
            cmp     w5, w3
            bgt     G_M000_IG31
 
G_M000_IG23:                ;; offset=0x025C
            add     w19, w19, #1
            cmp     w19, w1
            beq     G_M000_IG31
 
G_M000_IG24:                ;; offset=0x0268
            cmp     w19, w1
            bhs     G_M000_IG58
            ldrb    w2, [x0, w19, UXTW #2]
            cmp     w2, #93
            beq     G_M000_IG15
 
G_M000_IG25:                ;; offset=0x027C
            cmp     w2, #91
            beq     G_M000_IG22
            b       G_M000_IG03
 
G_M000_IG26:                ;; offset=0x0288
            add     w7, w7, #8
            cmp     w7, w6
            ble     G_M000_IG07
            b       G_M000_IG36
 
G_M000_IG27:                ;; offset=0x0298
            add     w7, w7, #8
            cmp     w7, w6
            ble     G_M000_IG10
            b       G_M000_IG41
 
G_M000_IG28:                ;; offset=0x02A8
            add     w19, w19, #1
            sub     w5, w5, #1
            cbz     w5, G_M000_IG33
 
G_M000_IG29:                ;; offset=0x02B4
            cmp     w19, w1
            bge     G_M000_IG17
            b       G_M000_IG16
 
G_M000_IG30:                ;; offset=0x02C0
            mvn     w19, w2
 
G_M000_IG31:                ;; offset=0x02C4
            str     w19, [x4]
            mov     w0, wzr
 
G_M000_IG32:                ;; offset=0x02CC
            ldr     x19, [sp, #0x48]
            ldp     fp, lr, [sp], #0x50
            ret     lr
 
G_M000_IG33:                ;; offset=0x02D8
            str     w19, [x4]
            mov     w0, #1
 
G_M000_IG34:                ;; offset=0x02E0
            ldr     x19, [sp, #0x48]
            ldp     fp, lr, [sp], #0x50
            ret     lr
 
G_M000_IG35:                ;; offset=0x02EC
            mvn     w2, w7
            b       G_M000_IG14
 
G_M000_IG36:                ;; offset=0x02F4
            ldr     w2, [fp, #0x40]
            cmp     w7, w2
            bge     G_M000_IG39
            b       G_M000_IG38
 
G_M000_IG37:                ;; offset=0x0304
            add     w7, w7, #1
            b       G_M000_IG36
 
G_M000_IG38:                ;; offset=0x030C
            ldr     w2, [fp, #0x40]
            cmp     w7, w2
            bhs     G_M000_IG58
            ldr     x2, [fp, #0x38]
            ldrb    w2, [x2, w7, UXTW #2]
            sub     w2, w2, #48
            cmp     w2, #9
            bls     G_M000_IG37
 
G_M000_IG39:                ;; offset=0x032C
            b       G_M000_IG09
 
G_M000_IG40:                ;; offset=0x0330
            cmp     w7, w6
            bge     G_M000_IG09
            cmp     w7, w6
            bhs     G_M000_IG58
            ldrb    w2, [x2, w7, UXTW #2]
            sub     w2, w2, #48
            cmp     w2, #9
            bls     G_M000_IG35
            b       G_M000_IG09
 
G_M000_IG41:                ;; offset=0x0354
            ldr     w2, [fp, #0x30]
            cmp     w7, w2
            bge     G_M000_IG44
            b       G_M000_IG43
 
G_M000_IG42:                ;; offset=0x0364
            add     w7, w7, #1
            b       G_M000_IG41
 
G_M000_IG43:                ;; offset=0x036C
            ldr     w2, [fp, #0x30]
            cmp     w7, w2
            bhs     G_M000_IG58
            ldr     x2, [fp, #0x28]
            ldrb    w2, [x2, w7, UXTW #2]
            sub     w2, w2, #48
            cmp     w2, #9
            bls     G_M000_IG42
 
G_M000_IG44:                ;; offset=0x038C
            b       G_M000_IG12
 
G_M000_IG45:                ;; offset=0x0390
            add     w7, w7, #1
            cmp     w7, w1
            cset    x2, lt
            cbz     w2, G_M000_IG47
            cmp     w7, w1
            bhs     G_M000_IG58
            ldrb    w2, [x0, w7, UXTW #2]
            mov     w6, #45
            cmp     w2, #43
            ccmp    w2, w6, z, ne
            bne     G_M000_IG46
            mov     w2, #1
            b       G_M000_IG47
 
G_M000_IG46:                ;; offset=0x03C4
            mov     w2, wzr
 
G_M000_IG47:                ;; offset=0x03C8
            cbz     w2, G_M000_IG48
            add     w7, w7, #1
 
G_M000_IG48:                ;; offset=0x03D0
            cmp     w7, w1
            beq     G_M000_IG35
            cmp     w7, w1
            bhs     G_M000_IG58
            ldrb    w2, [x0, w7, UXTW #2]
            sub     w2, w2, #48
            cmp     w2, #9
            bhi     G_M000_IG35
            str     x0, [fp, #0x18]
            str     w1, [fp, #0x20]
            add     w7, w7, #1
            b       G_M000_IG50
 
G_M000_IG49:                ;; offset=0x0400
            ldr     w2, [fp, #0x20]
            sub     w2, w2, w7
            mov     w6, w7
            add     x6, x6, w2, UXTW
            ldr     w8, [fp, #0x20]
            cmp     x6, x8
            bhi     G_M000_IG56
            ldr     x6, [fp, #0x18]
            mov     w8, w7
            add     x6, x6, x8
            cmp     w2, #8
            blt     G_M000_IG57
            ldr     x2, [x6]
            movz    x6, #0x4646
            movk    x6, #0x4646 LSL #16
            movk    x6, #0x4646 LSL #32
            movk    x6, #0x4646 LSL #48
            add     x6, x2, x6
            movz    x8, #0xCFD0
            movk    x8, #0xCFCF LSL #16
            movk    x8, #0xCFCF LSL #32
            movk    x8, #0xCFCF LSL #48
            add     x2, x2, x8
            orr     x2, x6, x2
            and     x2, x2, #0x8080808080808080
            cbnz    x2, G_M000_IG51
            add     w7, w7, #8
 
G_M000_IG50:                ;; offset=0x046C
            ldr     w2, [fp, #0x20]
            sub     w2, w2, #8
            cmp     w7, w2
            ble     G_M000_IG49
            b       G_M000_IG52
 
G_M000_IG51:                ;; offset=0x0480
            rbit    x2, x2
            clz     x2, x2
            add     w7, w7, w2,  ASR #3
            b       G_M000_IG55
 
G_M000_IG52:                ;; offset=0x0490
            ldr     w2, [fp, #0x20]
            cmp     w7, w2
            bge     G_M000_IG55
            b       G_M000_IG54
 
G_M000_IG53:                ;; offset=0x04A0
            add     w7, w7, #1
            b       G_M000_IG52
 
G_M000_IG54:                ;; offset=0x04A8
            ldr     w2, [fp, #0x20]
            cmp     w7, w2
            bhs     G_M000_IG58
            ldr     x2, [fp, #0x18]
            ldrb    w2, [x2, w7, UXTW #2]
            sub     w2, w2, #48
            cmp     w2, #9
            bls     G_M000_IG53
 
G_M000_IG55:                ;; offset=0x04C8
            b       G_M000_IG13
 
G_M000_IG56:                ;; offset=0x04CC
            movz    x0, #0x7C18
            movk    x0, #0x776 LSL #16
            movk    x0, #1 LSL #32
            ldr     x0, [x0]
            blr     x0
            brk     #0
 
G_M000_IG57:                ;; offset=0x04E4
            mov     w0, #40
            movz    x1, #0x5878
            movk    x1, #0x776 LSL #16
            movk    x1, #1 LSL #32
            ldr     x1, [x1]
            blr     x1
            brk     #0
 
G_M000_IG58:                ;; offset=0x0500
            bl      CORINFO_HELP_RNGCHKFAIL
            brk     #0
 
; Total bytes of code 1288
