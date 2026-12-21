from transfer import witnessed_interval as transfer
hit=dict(discovery=.8,heldout=.9,margin=.4)
other=dict(discovery=.7,heldout=.6,margin=.3)
a=(0,6,1.,.1,hit)
b=(6,12,1.,.101,other)
assert transfer(1,3,[a])==(1.1,3.1,hit)
assert transfer(3,9,[b,a])==(3.1,9.101,other)
assert transfer(1,6,[a]) is not None
assert transfer(1,7,[a]) is None
assert transfer(3,9,[a,(6,12,1.,.2,other)]) is None
assert transfer(3,9,[a,(6.01,12,1.,.101,other)]) is None
assert transfer(0,1,[b]) is None
assert transfer(8,8,[b]) is None
assert transfer(8,7,[b]) is None
assert transfer(2,3,[]) is None
assert transfer(3,9,[a,(6,12,1.1,.101,other)]) is None
print("11 transfer checks passed")
