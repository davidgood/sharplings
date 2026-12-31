#import "@preview/orange-book:0.7.1": book, part as book-part, chapter, appendices

#let navy = rgb("#173451")
#let teal = rgb("#287773")
#let charcoal = rgb("#41464C")

// Use inline content for Orange Book's three-column rows. A grid inserts
// Div tags that PDF/UA disallows inside a table of contents entry.
#show outline: it => {
  show box.where(width: 100%): row => {
    let cells = row.body.children.find(child => child.func() == grid)
    if cells == none { return row }
    let (number, title, page) = cells.children
    block(width: 100%, inset: row.inset, par({
      set align(left)
      box(width: 1.2cm, number.body)
      title.body
      page.body
    }))
  }
  it
}

// Orange Book builds each contents part heading from two tinted boxes.
#let part-label(width, color, body) = box(
  width: width,
  inset: (top: 7pt, bottom: 5pt),
  stroke: (bottom: 0.6pt + teal.lighten(45%)),
  {
    show regex(".+"): match => text(fill: color, weight: "bold", size: 14pt, match.text)
    body
  },
)
#show box.where(fill: charcoal.lighten(80%)): it => {
  part-label(it.width, teal, it.body.body)
}
#show box.where(fill: charcoal.lighten(60%)): it => {
  part-label(it.width, navy, it.body.body)
}

#show: book.with(
  title: [$title$],
  author: "$for(by-author)$$it.name.literal$$sep$, $endfor$",
  date: "$date$",
  main-color: charcoal,
  outline-depth: $toc-depth$,
)

#show heading.where(level: 1): set text(fill: navy)

// Keep the margin number inline so it shares the heading's PDF tag.
#show heading.where(level: 2): it => block({
  set text(size: 15pt, weight: "bold")
  if it.numbering != none {
    context {
      let number = text(fill: charcoal, counter(heading).display(it.numbering))
      box(width: 0pt, move(dx: -measure(number).width - 7mm, number))
    }
  }
  it.body
})

// Maintain AA contrast on the slate background.
#let StringTok(s) = text(fill: rgb("#17633E"), raw(s))
#let CharTok = StringTok
#let SpecialStringTok = StringTok
#let VerbatimStringTok = StringTok
#let AttributeTok(s) = text(fill: rgb("#526019"), raw(s))

// Keep Pandoc's highlighted lines and line numbers inside a new frame.
#let highlight = Skylighting
#let Skylighting(..args) = block(
  width: 100%,
  fill: rgb("#E5EAF0"),
  stroke: (left: 2pt + navy),
  inset: 10pt,
  radius: (right: 2pt),
  highlight(..args).body,
)

// Keep Orange Book's part numbering and outline, omitting its full-page tint.
#let part(title) = {
  // Orange Book wraps the part outline in an inline box, creating a P around TOC.
  show box.where(width: 9.5cm): it => block(width: it.width, it.body)
  show block.where(width: 100%, height: 100%): none
  // Quarto strips the trailing hash when it turns this part into a heading.
  book-part(if title == [Modern C] { [Modern C\#] } else { title })
}
