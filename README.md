# ConnectHub - DSA Lab Project

ConnectHub is a social networking application developed as a Data Structures & Algorithms lab project. It is implemented in two separate versions:

## Project Structure

```
Lab Project/
├── CLI Based/           # C++ terminal-based version
├── GUI Based/           # C# Windows Forms version
└── DSA-LAB-Project.pdf  # Project brief/documentation
```

---

## CLI Based (C++)

A command-line interface implementation using C++.

### Features
- User registration & login
- Create, delete, edit posts
- Like/unlike & comment on posts
- Friend management (add/remove/view)
- Feed queue, navigation history
- Undo actions
- Search & sort posts/friends
- File-based persistence (`database.txt`)

### Data Structures Used
- **Linked List** – friend list, comments, feed queue, navigation & action history
- **Queue** – feed queue for post browsing
- **Stack** – action history for undo functionality
- **Doubly Linked List** – bidirectional navigation history
- **QuickSort / InsertionSort** – post sorting

### Files
| File | Description |
|------|-------------|
| `Main.cpp` | Entry point |
| `ConnectHub.h` / `.cpp` | Core application logic |
| `User.h` / `.cpp` | User model with friend linked list |
| `Post.h` / `.cpp` | Post model with comment linked list |
| `Database.h` / `.cpp` | File-based save/load |
| `database.txt` | Persistence file |

---

## GUI Based (C#)

A Windows Forms (WinForms) desktop application using C# and .NET Framework.

### Features
- User registration, login, profile management (bio, location, website, birth date)
- Post creation, editing, deletion
- Like/unlike posts with toggle
- Commenting on posts
- Friend request system (send/accept/decline)
- Feed with post sorting (BubbleSort, QuickSort, MergeSort)
- Profile page with completion percentage
- Notifications for friend requests
- Search users & posts
- Settings panel
- Undo actions via action history stack

### Data Structures Used (Custom Implementations)
- **CustomQueue\<T\>** – feed queue (backed by `LinkedList<T>`)
- **CustomStack\<T\>** – action history & undo (backed by `LinkedList<T>`)
- **FriendList** – singly linked list of friends
- **BubbleSort** – sorting friends A–Z / Z–A & posts by likes / date / comments
- **QuickSort** – sorting posts by likes
- **MergeSort** – stable sorting posts by date
- **LinkedList\<T\>** – comments on posts (.NET built-in)
- **Binary search (file-based)** – user lookup in database

### Architecture
```
ConnectHub/
├── Program.cs              # Entry point
├── Form1.cs / .Designer.cs # Main form
├── Models/
│   ├── User.cs
│   ├── Post.cs
│   └── FriendRequest.cs
├── DataStructures/
│   ├── CustomQueue.cs
│   ├── CustomStack.cs
│   ├── FriendList.cs
│   └── SortingAlgorithms.cs
├── Forms/
│   ├── LoginForm, RegisterForm, ProfileForm
│   ├── FriendsForm, CommentForm, EditPostForm
│   ├── NotificationsForm, SettingsForm
│   └── ListItem.cs (custom list control)
├── Services/
│   ├── UserService.cs
│   ├── PostService.cs
│   ├── FeedService.cs
│   ├── FileDatabase.cs
│   └── ValidationHelper.cs
└── Properties/
```

---

## How to Run

### CLI Based
```bash
cd "CLI Based"
g++ Main.cpp ConnectHub.cpp User.cpp Post.cpp Database.cpp -o ConnectHub.exe
./ConnectHub.exe
```

### GUI Based
Open `GUI Based/ConnectHub/ConnectHub.sln` in Visual Studio, then build and run (F5).
