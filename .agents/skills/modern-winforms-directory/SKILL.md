---
name: modern-winforms-directory
description: Apply the MyApp people-directory visual design system to another Windows Forms screen while preserving its existing behavior. Use when modernizing or restyling a WinForms form with a compact dark header, focused editor area, and clean data table.
---

# Modern WinForms directory design

Use this skill to carry the visual language of the MyApp people-management screen to another WinForms form. Adapt labels and controls to the destination screen's domain; do not copy people-specific text or change application behavior just to match the example.

## Design direction

Create a contemporary civic directory: calm, legible, and practical for maintaining records. The dark ink header is the signature element. Keep the editor and data surface quiet; avoid gradients, decorative cards, excessive rounding, icon-only actions, and extra visual chrome.

### Color tokens

| Token | Color | Use |
| --- | --- | --- |
| Ink | `#1B2B41` | Header, primary text, dark action button |
| Canvas | `#F1F5F9` | Main form background |
| Accent | `#F2C14E` | Primary create/save action only |
| Muted text | `#677588` | Field labels and table headings |
| Secondary header | `#344863` | Secondary header action |
| Header support text | `#C3CFDE` | Supporting title copy |
| Selection | `#DCE8F5` | Selected data-grid row |
| Grid line | `#E6EBF1` | Subtle horizontal separators |
| Alternate row | `#FAFBFD` | Alternating data-grid rows |
| Danger | `#B14343` | Destructive action text |
| White | `#FFFFFF` | Editor and table surfaces |

In WinForms, construct colors with `Color.FromArgb(r, g, b)` or use the corresponding hex values; keep colors centralized rather than scattering unexplained literals.

### Typography

- Use Segoe UI for body text and controls (10 pt baseline).
- Use Segoe UI Semibold for the main title (22 pt), section title (13 pt), table headers (9 pt), and action buttons (9 pt).
- Use sentence case and short, user-facing labels.

### Layout

Use a left-aligned, full-window layout with three functional bands:

```text
┌ dark header: screen title + concise purpose      [refresh] ┐
├ white editor: section title                               ┤
│ field labels and inputs                                   │
│ [primary] [save/update] [delete]                          │
├ white data grid                                            ┤
│ record columns                                             │
└───────────────────────────────────────────────────────────┘
```

- Center the window on launch; provide a useful default size around 1040 × 700 and a smaller minimum size around 780 × 580, adjusting for the target form's content.
- Give the header about 116 px of height with approximately 30 px horizontal inset. Place the title at the left and supporting copy below it; place a secondary refresh/list action at the right and keep it anchored when the header resizes.
- Place the editor below the header on a white surface, with approximately 28 px horizontal padding. Put labels directly above their corresponding inputs. Use proportional columns for related fields and a separate row for actions.
- Let the data grid fill the remaining space. It should be the main work area rather than a small card inside a larger empty canvas.
- Preserve the form's existing useful designer integration and avoid putting controls where they overlap on resize.

## Control styling

### Buttons

Use flat buttons with no border, a hand cursor, Segoe UI Semibold, and a minimum target height of about 38 px. Keep text visible and action-specific.

- Primary create action: Accent background and Ink text.
- Save/update action: Ink background and white text.
- Destructive action: White background and Danger text.
- Refresh or neutral action in the header: Secondary header background and white text.

Disable edit/delete until a record is selected. Ask for confirmation before irreversible deletion. Do not make several actions compete for the Accent color.

### Data grid

- Use a white background, no outer border or row headers, horizontal separators only, and a pale header row.
- Use full-row, single selection with `#DCE8F5` selection background and Ink selection text.
- Use a subtle alternate row color; target a row height near 42 px and header height near 44 px.
- Use readable cell padding and proportional column fill weights. Show useful user-facing properties only; omit internal identifiers unless the screen's users need them.
- Format date, currency, and other values for users rather than displaying raw storage representations.

### Inputs

Use familiar native WinForms controls, white backgrounds, restrained borders, clear labels, and enough horizontal space for the value. Keep input validation and domain rules unchanged.

## Application workflow

1. Inspect the target form, designer, event handlers, dependencies, and current behavior before editing.
2. Identify the form's title, primary record fields, list/grid, and destructive or secondary actions. Reuse existing controls and handlers wherever practical.
3. Apply the palette, typography, layout bands, and control styling above. Adapt the grid columns and fields to the target domain instead of copying People-specific names.
4. Preserve dependency injection, data binding, CRUD flows, validation, accessibility, and existing navigation. Do not put persistence or business logic in the visual styling code.
5. Keep text in the application's existing language and make action names consistent from button to confirmation/result.
6. Build the smallest affected project after the changes. Review the form for clipping, overlap, weak contrast, disabled-state clarity, and a useful empty/loading state when applicable.

## Acceptance checklist

- Existing form actions still call the same application/use-case layer and preserve the same user-visible behavior.
- The screen has a dark ink header, quiet white editor and grid surfaces, and a pale canvas.
- Accent yellow is reserved for the primary action; destructive action is visually distinct and confirmed.
- Controls remain readable and usable at the minimum window size.
- The grid selection, header, row spacing, and user-facing value formatting follow this design system.
- The affected project builds successfully.
