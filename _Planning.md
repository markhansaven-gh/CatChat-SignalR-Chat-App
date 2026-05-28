I'm laying out the HTML scaffolding for the project ahead of creating the CSS styling tomorrow:

1. account_create.html
2. account_forgotpassword_iscoming.html
3. account_forgotpassword.html
4. account_login.html
5. chat_inchat.html
6. chat_lobby.html
7. chat_profile.html

When we think of 'Account' and 'Chat', we're thinking controllers. In each html scaffolded page, I have the asp-controller="Name" and asp-action="ActionMethodName" as well.

These are as of now:

• AccountController Index()
• AccountController RegisterNewAccount()
• AccountController Login()
• AccountController ForgotPassword()
• AccountController ImageSelect_Image()
• AccountController ImageSelect_PageSelect()
• ChatController Index()
• ChatController EnterChatroom()
• ChatController LeaveChatroom()
• ChatController SendMessage()
