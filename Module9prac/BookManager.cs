using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module9prac
{
    public class BookManager
    {
        LinkedList<Book> books_;
        public BookManager()
        {
            books_ = new LinkedList<Book>();
        }
        public void Add(Book book)
        {
            if (book == null)
            {
                throw new ArgumentNullException();
            }
            books_.AddLast(book);
        }

        public void Remove(int id)
        {
            var bookNode = books_.First;
            while (bookNode != null)
            {
                if (bookNode.Value.Id == id)
                {
                    books_.Remove(bookNode);
                    return;
                }
                bookNode = bookNode.Next;
            }
        }
        public void UpdateBookId(string title, int newId)
        {
            if (title == null)
            {
                throw new ArgumentNullException();
            }
            var bookNode = books_.First;
            while (bookNode != null)
            {
                if (bookNode.Value.Title == title)
                {
                    bookNode.Value.Id = newId;
                    return;
                }
                bookNode = bookNode.Next;
            }
        }

        public void UpdateBookTitle(int id, string newTitle)
        {
            if (newTitle == null)
            {
                throw new ArgumentNullException();
            }
            var bookNode = books_.First;
            while (bookNode != null)
            {
                if (bookNode.Value.Id == id)
                {
                    bookNode.Value.Title = newTitle;
                    return;
                }
                bookNode = bookNode.Next;
            }
        }
        public void UpdateBookAuthor(int id, string newAuthor)
        {
            if (newAuthor == null)
            {
                throw new ArgumentNullException();
            }
            var bookNode = books_.First;
            while (bookNode != null)
            {
                if (bookNode.Value.Id == id)
                {
                    bookNode.Value.Author = newAuthor;
                    return;
                }
                bookNode = bookNode.Next;
            }
        }
        public void UpdateBookGenre(int id, string newGenre)
        {
            if (newGenre == null)
            {
                throw new ArgumentNullException();
            }
            var bookNode = books_.First;
            while (bookNode != null)
            {
                if (bookNode.Value.Id == id)
                {
                    bookNode.Value.Genre = newGenre;
                    return;
                }
                bookNode = bookNode.Next;
            }
        }
        public void UpdateBookYear(int id, int newYear)
        {
            var bookNode = books_.First;
            while (bookNode != null)
            {
                if (bookNode.Value.Id == id)
                {
                    bookNode.Value.Year = newYear;
                    return;
                }
                bookNode = bookNode.Next;
            }
        }

        public void SearchBooks(string searchTerm)
        {
            if (searchTerm == null)
            {
                throw new ArgumentNullException();
            }
            var results = books_.Where(book => book.Title.Contains(searchTerm) ||
                                               book.Author.Contains(searchTerm) ||
                                               book.Genre.Contains(searchTerm) ||
                                               book.Year.ToString().Contains(searchTerm));
            Console.WriteLine("Search results for \"" + searchTerm + "\":");
            foreach (var book in results)
            {
                Console.WriteLine(book + "\n");
            }
        }
        public void AddBookToFront(Book book)
        {
            if (book == null)
            {
                throw new ArgumentNullException();
            }
            books_.AddFirst(book);
        }
        public void AddBookToEnd(Book book)
        {
            if (book == null)
            {
                throw new ArgumentNullException();
            }
            books_.AddLast(book);
        }
        public void AddBookToPosition(Book book, int position)
        {
            if (book == null)
            {
                throw new ArgumentNullException();
            }
            if (position < 0 || position > books_.Count)
            {
                throw new ArgumentOutOfRangeException();
            }
            if (position == 0)
            {
                books_.AddFirst(book);
                return;
            }
            if (position == books_.Count)
            {
                books_.AddLast(book);
                return;
            }
            var currentNode = books_.First;
            for (int i = 0; i < position - 1; i++)
            {
                currentNode = currentNode.Next;
            }
            books_.AddAfter(currentNode, book);
        }

        public void RemoveBookAtFront()
        {
            if (books_.Count == 0)
            {
                throw new InvalidOperationException("The book list is empty.");
            }
            books_.RemoveFirst();
        }

        public void RemoveBookAtEnd()
        {
            if (books_.Count == 0)
            {
                throw new InvalidOperationException("The book list is empty.");
            }
            books_.RemoveLast();
        }

        public void RemoveBookAtPosition(int position)
        {
            if (position < 0 || position >= books_.Count)
            {
                throw new ArgumentOutOfRangeException();
            }
            if (position == 0)
            {
                books_.RemoveFirst();
                return;
            }
            if (position == books_.Count - 1)
            {
                books_.RemoveLast();
                return;
            }
            var currentNode = books_.First;
            for (int i = 0; i < position; i++)
            {
                currentNode = currentNode.Next;
            }
            books_.Remove(currentNode);
        }
        public IEnumerator<Book> GetEnumerator()
        {
            var currentNode = books_.First;
            while (currentNode != null)
            {
                yield return currentNode.Value;
                currentNode = currentNode.Next;
            }
        }
    }
}
