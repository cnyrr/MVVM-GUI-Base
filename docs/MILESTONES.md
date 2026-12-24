# Milestones

What is done, what comes next for the shell, and what is still open.
The order below is a proposal. Nothing here has a date yet.

**Shell or app?** The shell owns the mechanism: windows, layers, navigation, styling, wiring.
The app owns the content: pages, text, and what happens with a result.

## Done

| Milestone | Result |
|---|---|
| Navigation without parameters | `NavigateAsync<TViewModel>()`. State lives in the ViewModel or a shared model. |
| Self-contained shell | The shell supplies its own screen, resources and view mapping. The app supplies pages, title and window. |
| Shell and app names separated | The shell holds only the names it uses, apart from three theme colours listed under open findings. |
| File-by-file review | Stale comments corrected, contained defects fixed. The rest is listed under open findings. |

## Shell backlog

### 1. Logging

**Today:** every `ViewModelBase` has a `Logger`, but nothing writes to it. Navigation catches
errors from guards, lifecycle hooks and page cleanup and drops them.

- [ ] Log every error navigation catches, with the page type and the operation
- [ ] Log unhandled exceptions, including those from background tasks
- [ ] Log startup, shutdown, and each navigation at debug level
- [ ] Write to a file, with a size or age limit

**Done when:** a page that throws in a guard or hook leaves a log entry naming that page.

**To decide:** whether the shell writes the log file, or only logs and leaves the destination to the app.

### 2. Modals

A modal shows an app page on top of the shell and blocks everything behind it until it closes.

- [ ] A service that opens a modal by ViewModel type and returns its result
- [ ] `AddModal<TViewModel, TView>()` on `ShellBuilder`, matching `AddPage`
- [ ] A modal layer in `ShellView`, above the sidebar, with its own scrim in the existing scrim colour
- [ ] Keep keyboard focus inside the modal, and return it to where it was on close
- [ ] Close on Esc, unless the modal refuses
- [ ] A bench page that covers opening, returning a result, and refusing to close

**Done when:** a page can await a modal and get a typed result, and nothing behind it reacts to
mouse or keyboard.

**To decide:** whether a modal can open another modal, and whether toasts appear above modals.

### 3. Dialogs

A dialog is a ready-made modal for a common question, so an app does not build its own view.
Needs milestone 2.

- [ ] Message: text and one button
- [ ] Confirm: two buttons, returns yes or no
- [ ] Confirm with a destructive style, for actions that cannot be undone
- [ ] All text supplied by the app, including button labels
- [ ] A bench page, including a navigation guard that asks before leaving

**Done when:** `INavigationGuard` can ask "Discard changes?" with one awaited call.

**To decide:** whether file open and save dialogs belong here.

## Open findings

Found in review and not scheduled. These need a decision or a larger change.

### Navigation

- [ ] **Overlapping navigations.** Nothing stops a second navigation while the first is waiting.
      A page can be added twice, two Backs can throw, and if a page fails to load after the user
      has moved on, the wrong page is removed. Fix before building dialogs into guards, because a
      dialog makes that wait much longer.
- [ ] **Slow pages hold up the shell.** Navigation waits for the new page to load. Until then the
      sidebar tabs are disabled, and at startup the window does not appear.
- [ ] **Failed page creation loses pages.** The forward pages are discarded before the new page is
      created, so they are gone even if creating it fails.
- [ ] **Failed first load.** The user returns to the previous page, but that page is not told it is
      current again.
- [ ] **Going back does not cancel loading.** Going forward again starts a second load on the same page.
- [ ] **Guards are not told why.** A guard cannot tell a tab switch, which loses nothing, from
      other navigation.
- [ ] **Disposable pages stay in memory** until the app closes. No page is disposable today.
      Deferred on purpose.

### Shell

- [ ] **App colours per theme.** An app cannot supply its own light and dark colours. Because of
      this, `Brush.Border.Default`, `Brush.Content.OnAccent` and `Brush.Surface.Overlay` are still
      in the shell although only the bench uses them.
- [ ] **Sidebar stays open** when the user picks the tab that is already active.
- [ ] **Sidebar has no keyboard close.** Esc does nothing.
- [ ] **Long tab lists are cut off.** The sidebar does not scroll.

### Bench and tests

- [ ] **Dark theme is never shown.** The bench has no way to switch theme.
- [ ] **Status labels are hard to read.** White text on the status colours has a contrast of 1.7 to
      2.8 in dark theme, and about 3.2 for Warning and Success in light theme. 4.5 is the usual
      minimum.
- [ ] **No automated tests.** Navigation is internal, so a test project needs access to it.
