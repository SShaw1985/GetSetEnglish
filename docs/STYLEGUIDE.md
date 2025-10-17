## GetSetEnglish UI Style Guide (Untitled UI-inspired)

This app uses a centralized design system inspired by the Untitled UI kit.

### Tokens
- **Colors**: `Resources/Styles/Colors.xaml` — brand and grayscale colors as `Color` and `SolidColorBrush` resources.
- **Typography**: `Resources/Styles/Type.xaml` — font families, sizes, and text styles.
- **Spacing/Radius/Elevation**: `Resources/Styles/Spacing.xaml` — spacing `Thickness` tokens, corner radii, and elevation styles.

### Components
- `Resources/Styles/Components.xaml` contains reusable styles:
  - **Buttons**: `Button.Primary`, `Button.Secondary`, `Button.Tertiary`
  - **Inputs**: `Entry.Filled`, `Editor.Filled`
  - **Cards**: `Card`
  - **Text**: `Text.Display`, `Text.Heading`, `Text.Subheading`, `Text.Body`, `Text.Small`, `Text.Caption`

### Usage examples
```xml
<Button Style="{StaticResource Button.Primary}" Text="Continue" />
<Entry Style="{StaticResource Entry.Filled}" Placeholder="Email" />
<Frame Style="{StaticResource Card}">
  <Label Style="{StaticResource Text.Heading}" Text="Welcome" />
</Frame>
```

### Typography
- Fonts come from `Resources/Fonts` (`OpenSans` regular/semibold).
- Use text styles instead of raw sizes for consistency.

### Spacing
- Use `Space-*` tokens for `Margin`/`Padding` where applicable.
- Corner radii: `Radius-sm`/`md`/`lg`/`xl`/`2xl`.

### Theming
- `AppThemeBinding` is used in styles for light/dark adjustment.
- Android native colors are aligned in `Platforms/Android/Resources/values/colors.xml`.

### Adding new components
1. Create reusable style in `Resources/Styles/Components.xaml`.
2. Prefer composing tokens from `Colors.xaml`, `Type.xaml`, and `Spacing.xaml`.
3. Avoid setting raw values directly in pages.

## Google Calendar setup
- Create a Google Cloud project and enable the Calendar API.
- Create a Service Account and download the JSON key. Replace placeholder values in `Resources/Raw/google-service-account.json` or supply your own asset path in `GoogleCalendarOptions`.
- Share the target Google Calendar with the service account email with appropriate permissions.
- Set `CalendarId` in DI config in `MauiProgram.cs` (e.g., a calendar email or `primary`).
- For Workspace domain-wide delegation, set `ImpersonateUser` to a user who has access to the calendar.

See also: `docs/GOOGLE_CALENDAR_SETUP.md` for full step-by-step instructions.


